import { useState, useEffect } from 'react';
import { prescriptionsApi, appointmentsApi } from '../api/client';
import type { PrescriptionDto, PrescriptionItemDto, AppointmentDto } from '../api/client';

export default function Prescriptions() {
  const [list, setList] = useState<PrescriptionDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [tcSearch, setTcSearch] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [appointments, setAppointments] = useState<AppointmentDto[]>([]);
  const [form, setForm] = useState({ appointmentId: 0, notes: '', items: [{ drugName: '', dosage: '', frequency: '', duration: '', instructions: '' }] as PrescriptionItemDto[] });
  const [submitting, setSubmitting] = useState(false);

  const loadList = () => {
    setLoading(true);
    setError('');
    prescriptionsApi.getMy(tcSearch.trim() || undefined).then(({ data }) => setList(data)).catch((e) => setError(e.response?.data?.error || 'Yüklenemedi')).finally(() => setLoading(false));
  };

  useEffect(() => { loadList(); }, [tcSearch]);

  useEffect(() => {
    if (showForm) {
      appointmentsApi.getMy().then(({ data }) => setAppointments(data)).catch(() => setAppointments([]));
    }
  }, [showForm]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    const validItems = form.items.filter((i) => i.drugName.trim());
    if (!form.appointmentId || validItems.length === 0) {
      setError('Randevu seçin ve en az bir ilaç girin.');
      return;
    }
    setSubmitting(true);
    try {
      await prescriptionsApi.create({
        appointmentId: form.appointmentId,
        notes: form.notes || undefined,
        items: validItems.map((i) => ({ drugName: i.drugName.trim(), dosage: i.dosage || undefined, frequency: i.frequency || undefined, duration: i.duration || undefined, instructions: i.instructions || undefined })),
      });
      setSuccess('Reçete oluşturuldu.');
      setForm({ appointmentId: 0, notes: '', items: [{ drugName: '', dosage: '', frequency: '', duration: '', instructions: '' }] });
      setShowForm(false);
      loadList();
    } catch (err: unknown) {
      const msg = err && typeof err === 'object' && 'response' in err ? (err as { response?: { data?: { error?: string } } }).response?.data?.error : 'Reçete oluşturulamadı';
      setError(String(msg));
    } finally {
      setSubmitting(false);
    }
  };

  const addItem = () => setForm((f) => ({ ...f, items: [...f.items, { drugName: '', dosage: '', frequency: '', duration: '', instructions: '' }] }));
  const removeItem = (idx: number) => setForm((f) => ({ ...f, items: f.items.filter((_, i) => i !== idx) }));

  if (loading && list.length === 0) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Reçeteler</h2>
      <p className="muted" style={{ marginBottom: '0.5rem' }}>Yazdığınız reçeteler. TC Kimlik No ile arayabilirsiniz.</p>
      {error && <p className="error" style={{ marginBottom: '1rem' }}>{error}</p>}
      {success && <p style={{ color: 'green', marginBottom: '1rem' }}>{success}</p>}

      <div style={{ marginBottom: '1rem', display: 'flex', gap: '0.5rem', alignItems: 'center' }}>
        <input type="text" placeholder="TC Kimlik No ile ara..." value={tcSearch} onChange={(e) => setTcSearch(e.target.value)} className="search-input" style={{ marginBottom: 0 }} />
        <button type="button" className="btn-primary" onClick={() => { setShowForm(!showForm); setError(''); setSuccess(''); }}>{showForm ? 'İptal' : 'Yeni reçete'}</button>
      </div>

      {showForm && (
        <form onSubmit={handleCreate} className="card" style={{ maxWidth: '560px', marginBottom: '1.5rem', padding: '1rem' }}>
          <h3 style={{ marginTop: 0 }}>Yeni reçete</h3>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
            <label>Randevu *</label>
            <select value={form.appointmentId} onChange={(e) => setForm((f) => ({ ...f, appointmentId: Number(e.target.value) }))} required>
              <option value={0}>-- Seçin --</option>
              {appointments.map((a) => <option key={a.id} value={a.id}>{a.appointmentDate?.slice(0, 10)} {a.startTime} — {a.patientName}</option>)}
            </select>
            <label>Not</label>
            <input type="text" value={form.notes} onChange={(e) => setForm((f) => ({ ...f, notes: e.target.value }))} />
            <label>İlaçlar *</label>
            {form.items.map((item, idx) => (
              <div key={idx} className="card" style={{ padding: '0.75rem', background: '#f8fafc' }}>
                <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '0.5rem' }}>
                  <input type="text" placeholder="İlaç adı" value={item.drugName} onChange={(e) => setForm((f) => ({ ...f, items: f.items.map((it, i) => i === idx ? { ...it, drugName: e.target.value } : it) }))} />
                  <input type="text" placeholder="Doz" value={item.dosage} onChange={(e) => setForm((f) => ({ ...f, items: f.items.map((it, i) => i === idx ? { ...it, dosage: e.target.value } : it) }))} />
                  <input type="text" placeholder="Kullanım (örn: 2x1)" value={item.frequency} onChange={(e) => setForm((f) => ({ ...f, items: f.items.map((it, i) => i === idx ? { ...it, frequency: e.target.value } : it) }))} />
                  <input type="text" placeholder="Süre (örn: 7 gün)" value={item.duration} onChange={(e) => setForm((f) => ({ ...f, items: f.items.map((it, i) => i === idx ? { ...it, duration: e.target.value } : it) }))} />
                </div>
                <input type="text" placeholder="Kullanım talimatı" value={item.instructions} onChange={(e) => setForm((f) => ({ ...f, items: f.items.map((it, i) => i === idx ? { ...it, instructions: e.target.value } : it) }))} style={{ marginTop: '0.5rem', width: '100%' }} />
                <div style={{ marginTop: '0.5rem' }}>
                  <button type="button" onClick={() => removeItem(idx)}>Kaldır</button>
                </div>
              </div>
            ))}
            <button type="button" onClick={addItem}>İlaç ekle</button>
          </div>
          <div style={{ marginTop: '1rem', display: 'flex', gap: '0.5rem' }}>
            <button type="submit" className="btn-primary" disabled={submitting}>{submitting ? 'Kaydediliyor...' : 'Reçete yaz'}</button>
            <button type="button" onClick={() => setShowForm(false)}>İptal</button>
          </div>
        </form>
      )}

      <table className="data-table">
        <thead>
          <tr>
            <th>Reçete No</th>
            <th>Hasta</th>
            <th>Tarih</th>
          </tr>
        </thead>
        <tbody>
          {list.map((p) => (
            <tr key={p.id}>
              <td>{p.prescriptionNo ?? p.id}</td>
              <td>{p.patientName ?? '-'}</td>
              <td>{p.createdAt?.slice(0, 16)}</td>
            </tr>
          ))}
        </tbody>
      </table>
      {list.length === 0 && <p>Reçete bulunamadı. TC ile arama yapıyorsanız eşleşen hasta olmayabilir.</p>}
    </div>
  );
}
