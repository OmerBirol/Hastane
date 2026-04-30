import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { appointmentsApi, patientsApi, doctorsApi } from '../api/client';
import type { AppointmentDto, PatientDto, DoctorDto } from '../api/client';

export default function Appointments() {
  const { hasRole, user } = useAuth();
  const canCreate = hasRole('Admin') || hasRole('Veznedar') || hasRole('Secretary');
  const isSecretary = hasRole('Secretary');
  const [list, setList] = useState<AppointmentDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [date, setDate] = useState(() => new Date().toISOString().slice(0, 10));

  const [showForm, setShowForm] = useState(false);
  const [patients, setPatients] = useState<PatientDto[]>([]);
  const [doctors, setDoctors] = useState<DoctorDto[]>([]);
  const [form, setForm] = useState({
    patientId: 0,
    doctorId: user?.doctorId ?? 0,
    appointmentDate: new Date().toISOString().slice(0, 10),
    startTime: '09:00',
    endTime: '09:30',
    notes: '',
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const loadList = () => {
    setLoading(true);
    if (hasRole('Doctor')) {
      appointmentsApi.getMy(undefined, undefined).then(({ data }) => setList(data)).finally(() => setLoading(false));
    } else {
      appointmentsApi.getByDate(date).then(({ data }) => setList(data)).finally(() => setLoading(false));
    }
  };

  useEffect(() => { loadList(); }, [date, hasRole('Doctor'), isSecretary]);

  useEffect(() => {
    if (!showForm || !canCreate) return;
    setError('');
    patientsApi.search('', 0, 200)
      .then((res) => setPatients(res.data))
      .catch((err) => setError(err.response?.data?.error || err.message || 'Hasta listesi yüklenemedi'));
    if (isSecretary) {
      doctorsApi.getAll()
        .then((res) => {
          const assigned = (res.data || []).filter((d) => d.id === user?.doctorId);
          setDoctors(assigned);
          setForm((f) => ({ ...f, doctorId: user?.doctorId ?? 0 }));
        })
        .catch((err) => setError((prev) => prev ? `${prev}. ` : '' + (err.response?.data?.error || err.message || 'Doktor listesi yüklenemedi')));
    } else {
      doctorsApi.getAll()
        .then((res) => setDoctors(res.data))
        .catch((err) => setError((prev) => prev ? `${prev}. ` : '' + (err.response?.data?.error || err.message || 'Doktor listesi yüklenemedi')));
    }
  }, [showForm, canCreate, isSecretary, user?.doctorId]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    if (!form.patientId || !form.doctorId) {
      setError('Hasta ve doktor seçin.');
      return;
    }
    setSubmitting(true);
    try {
      await appointmentsApi.create({
        patientId: form.patientId,
        doctorId: form.doctorId,
        appointmentDate: form.appointmentDate,
        startTime: form.startTime,
        endTime: form.endTime || undefined,
        notes: form.notes || undefined,
      });
      setSuccess('Randevu oluşturuldu.');
      setForm({
        patientId: 0,
        doctorId: 0,
        appointmentDate: new Date().toISOString().slice(0, 10),
        startTime: '09:00',
        endTime: '09:30',
        notes: '',
      });
      setShowForm(false);
      loadList();
    } catch (err: unknown) {
      const msg = err && typeof err === 'object' && 'response' in err
        ? (err as { response?: { data?: { error?: string } } }).response?.data?.error || 'Randevu oluşturulamadı'
        : 'Randevu oluşturulamadı';
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Randevular</h2>
      {error && <p className="error" style={{ marginBottom: '1rem' }}>{error}</p>}
      {success && <p style={{ color: 'green', marginBottom: '1rem' }}>{success}</p>}

      {canCreate && (
        <div style={{ marginBottom: '1rem' }}>
          <button type="button" className="btn-primary" onClick={() => { setShowForm(!showForm); setError(''); setSuccess(''); }}>
            {showForm ? 'İptal' : 'Yeni randevu'}
          </button>
        </div>
      )}

      {showForm && canCreate && (
        <form onSubmit={handleCreate} className="card" style={{ maxWidth: '400px', marginBottom: '1.5rem', padding: '1rem' }}>
          <h3 style={{ marginTop: 0 }}>Yeni randevu</h3>
          <div className="form-grid">
            <label>Hasta *</label>
            <select value={form.patientId} onChange={(e) => setForm((f) => ({ ...f, patientId: Number(e.target.value) }))} required>
              <option value={0}>-- Hasta seçin --</option>
              {patients.map((p) => (
                <option key={p.id} value={p.id}>{p.firstName} {p.lastName} ({p.identityNumber})</option>
              ))}
            </select>
            <label>Doktor *</label>
            <select
              value={form.doctorId}
              onChange={(e) => setForm((f) => ({ ...f, doctorId: Number(e.target.value) }))}
              required
              disabled={isSecretary}
            >
              <option value={0}>-- Doktor seçin --</option>
              {doctors.map((d) => (
                <option key={d.id} value={d.id}>{d.fullName ?? `${d.firstName} ${d.lastName}`} {d.branchName ? `(${d.branchName})` : ''}</option>
              ))}
            </select>
            <label>Tarih *</label>
            <input type="date" value={form.appointmentDate} onChange={(e) => setForm((f) => ({ ...f, appointmentDate: e.target.value }))} required />
            <label>Başlangıç saati *</label>
            <input type="time" value={form.startTime} onChange={(e) => setForm((f) => ({ ...f, startTime: e.target.value.slice(0, 5) }))} required />
            <label>Bitiş saati</label>
            <input type="time" value={form.endTime} onChange={(e) => setForm((f) => ({ ...f, endTime: e.target.value.slice(0, 5) }))} />
            <label>Not</label>
            <input type="text" value={form.notes} onChange={(e) => setForm((f) => ({ ...f, notes: e.target.value }))} placeholder="İsteğe bağlı" />
          </div>
          <div style={{ display: 'flex', gap: '0.5rem', marginTop: '1rem' }}>
            <button type="submit" disabled={submitting} className="btn-primary">{submitting ? 'Kaydediliyor...' : 'Randevu oluştur'}</button>
            <button type="button" onClick={() => setShowForm(false)}>İptal</button>
          </div>
        </form>
      )}

      {!hasRole('Doctor') && (
        <input type="date" value={date} onChange={(e) => setDate(e.target.value)} className="search-input" style={{ marginBottom: '1rem' }} />
      )}
      <table className="data-table">
        <thead>
          <tr>
            <th>Tarih</th>
            <th>Saat</th>
            <th>Hasta</th>
            <th>Doktor / Branş</th>
            <th>Durum</th>
          </tr>
        </thead>
        <tbody>
          {list.map((a) => (
            <tr key={a.id}>
              <td>{a.appointmentDate?.slice(0, 10)}</td>
              <td>{a.startTime}</td>
              <td>{a.patientName ?? '-'}</td>
              <td>{a.doctorName} {a.branchName ? `(${a.branchName})` : ''}</td>
              <td>{a.status}</td>
            </tr>
          ))}
        </tbody>
      </table>
      {list.length === 0 && <p>Randevu bulunamadı.</p>}
    </div>
  );
}
