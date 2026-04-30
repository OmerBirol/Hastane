import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { patientsApi } from '../api/client';
import type { PatientDto } from '../api/client';

const emptyPatient = {
  identityNumber: '',
  firstName: '',
  lastName: '',
  birthDate: '',
  gender: '',
  phone: '',
  email: '',
  address: '',
  bloodType: '',
};

export default function Patients() {
  const { hasRole } = useAuth();
  const canCreate = hasRole('Admin') || hasRole('Secretary') || hasRole('Veznedar');
  const [list, setList] = useState<PatientDto[]>([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState(emptyPatient);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const isDoctor = hasRole('Doctor');

  const load = () => {
    setLoading(true);
    setError('');
    const promise = isDoctor
      ? patientsApi.getMy()
      : patientsApi.search(search, 0, 50);
    promise
      .then(({ data }) => setList(Array.isArray(data) ? data : []))
      .catch((err) => {
        setList([]);
        setError(err.response?.data?.error || err.message || 'Hasta listesi yüklenemedi.');
      })
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, [search, isDoctor]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    if (!form.identityNumber.trim() || !form.firstName.trim() || !form.lastName.trim() || !form.birthDate) {
      setError('TC, ad, soyad ve doğum tarihi zorunludur.');
      return;
    }
    setSubmitting(true);
    try {
      await patientsApi.create({
        identityNumber: form.identityNumber.trim(),
        firstName: form.firstName.trim(),
        lastName: form.lastName.trim(),
        birthDate: form.birthDate,
        gender: form.gender || undefined,
        phone: form.phone || undefined,
        email: form.email || undefined,
        address: form.address || undefined,
        bloodType: form.bloodType || undefined,
      });
      setSuccess('Hasta kaydı oluşturuldu.');
      setForm(emptyPatient);
      setShowForm(false);
      load();
    } catch (err: unknown) {
      const msg = err && typeof err === 'object' && 'response' in err
        ? (err as { response?: { data?: { error?: string } } }).response?.data?.error || 'Hasta eklenemedi'
        : 'Hasta eklenemedi';
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Hastalar</h2>
      {isDoctor && (
        <p className="muted" style={{ marginBottom: '0.5rem' }}>
          Sadece randevunuza girmiş hastalarınız listeleniyor.
        </p>
      )}
      {error && <p className="error" style={{ marginBottom: '1rem' }}>{error}</p>}
      {success && <p style={{ color: 'green', marginBottom: '1rem' }}>{success}</p>}

      {canCreate && (
        <div style={{ marginBottom: '1rem' }}>
          <button type="button" className="btn-primary" onClick={() => { setShowForm(!showForm); setError(''); setSuccess(''); }}>
            {showForm ? 'İptal' : 'Yeni hasta'}
          </button>
        </div>
      )}

      {showForm && canCreate && (
        <form onSubmit={handleCreate} className="card" style={{ maxWidth: '420px', marginBottom: '1.5rem', padding: '1rem' }}>
          <h3 style={{ marginTop: 0 }}>Yeni hasta</h3>
          <div className="form-grid">
            <label>TC Kimlik No *</label>
            <input type="text" value={form.identityNumber} onChange={(e) => setForm((f) => ({ ...f, identityNumber: e.target.value }))} placeholder="11 haneli" maxLength={11} required />
            <label>Ad *</label>
            <input type="text" value={form.firstName} onChange={(e) => setForm((f) => ({ ...f, firstName: e.target.value }))} required />
            <label>Soyad *</label>
            <input type="text" value={form.lastName} onChange={(e) => setForm((f) => ({ ...f, lastName: e.target.value }))} required />
            <label>Doğum tarihi *</label>
            <input type="date" value={form.birthDate} onChange={(e) => setForm((f) => ({ ...f, birthDate: e.target.value }))} required />
            <label>Cinsiyet</label>
            <select value={form.gender} onChange={(e) => setForm((f) => ({ ...f, gender: e.target.value }))}>
              <option value="">Seçin</option>
              <option value="E">Erkek</option>
              <option value="K">Kadın</option>
            </select>
            <label>Telefon</label>
            <input type="text" value={form.phone} onChange={(e) => setForm((f) => ({ ...f, phone: e.target.value }))} placeholder="05xxxxxxxxx" />
            <label>E-posta</label>
            <input type="email" value={form.email} onChange={(e) => setForm((f) => ({ ...f, email: e.target.value }))} />
            <label>Adres</label>
            <input type="text" value={form.address} onChange={(e) => setForm((f) => ({ ...f, address: e.target.value }))} />
            <label>Kan grubu</label>
            <select value={form.bloodType} onChange={(e) => setForm((f) => ({ ...f, bloodType: e.target.value }))}>
              <option value="">Seçin</option>
              <option value="A+">A+</option>
              <option value="A-">A-</option>
              <option value="B+">B+</option>
              <option value="B-">B-</option>
              <option value="AB+">AB+</option>
              <option value="AB-">AB-</option>
              <option value="0+">0+</option>
              <option value="0-">0-</option>
            </select>
          </div>
          <div style={{ display: 'flex', gap: '0.5rem', marginTop: '1rem' }}>
            <button type="submit" disabled={submitting} className="btn-primary">{submitting ? 'Kaydediliyor...' : 'Kaydet'}</button>
            <button type="button" onClick={() => setShowForm(false)}>İptal</button>
          </div>
        </form>
      )}

      {!isDoctor && (
        <input
          type="search"
          placeholder="Ad, soyad veya TC ile ara..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="search-input"
        />
      )}
      <table className="data-table">
        <thead>
          <tr>
            <th>TC</th>
            <th>Ad Soyad</th>
            <th>Doğum Tarihi</th>
            <th>Telefon</th>
          </tr>
        </thead>
        <tbody>
          {list.map((p) => (
            <tr key={p.id}>
              <td>{p.identityNumber}</td>
              <td>{p.firstName} {p.lastName}</td>
              <td>{p.birthDate?.slice(0, 10)}</td>
              <td>{p.phone ?? '-'}</td>
            </tr>
          ))}
        </tbody>
      </table>
      {list.length === 0 && <p>Kayıt bulunamadı.</p>}
    </div>
  );
}
