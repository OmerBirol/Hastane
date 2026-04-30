import { useState, useEffect } from 'react';
import { doctorsApi, usersApi, branchesApi } from '../api/client';
import type { DoctorDto, UserDto, BranchDto } from '../api/client';

export default function Doctors() {
  const [list, setList] = useState<DoctorDto[]>([]);
  const [users, setUsers] = useState<UserDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [form, setForm] = useState({
    userId: 0,
    branchId: 0,
    title: '',
    firstName: '',
    lastName: '',
    phone: '',
  });
  const [submitting, setSubmitting] = useState(false);

  const doctorUsers = users.filter((u) => u.roleName === 'Doctor');

  const load = () => {
    setLoading(true);
    doctorsApi
      .getAll()
      .then((res) => setList(res.data))
      .catch(() => setError('Doktor listesi yüklenemedi'))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  useEffect(() => {
    if (!showForm) return;
    setError('');
    Promise.all([usersApi.getAll(0, 200), branchesApi.getAll(false)])
      .then(([usersRes, branchesRes]) => {
        setUsers(usersRes.data);
        setBranches(branchesRes.data);
      })
      .catch(() => setError('Kullanıcı veya branş listesi yüklenemedi'));
  }, [showForm]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    if (form.userId <= 0 || form.branchId <= 0) {
      setError('Kullanıcı ve branş seçin.');
      return;
    }
    if (!form.firstName.trim() || !form.lastName.trim()) {
      setError('Ad ve soyad gerekli.');
      return;
    }
    setSubmitting(true);
    try {
      await doctorsApi.create({
        userId: form.userId,
        branchId: form.branchId,
        title: form.title.trim() || undefined,
        firstName: form.firstName.trim(),
        lastName: form.lastName.trim(),
        phone: form.phone.trim() || undefined,
      });
      setSuccess('Doktor kaydı oluşturuldu. Randevu ekranında artık listede görünecektir.');
      setForm({ userId: 0, branchId: 0, title: '', firstName: '', lastName: '', phone: '' });
      setShowForm(false);
      load();
    } catch (err: unknown) {
      const msg =
        err && typeof err === 'object' && 'response' in err
          ? (err as { response?: { data?: { error?: string } } }).response?.data?.error ||
            'Doktor eklenemedi'
          : 'Doktor eklenemedi';
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Doktorlar</h2>
      <p className="muted" style={{ marginBottom: '1rem' }}>
        Randevu ekranında doktor seçebilmek için önce burada doktor kaydı oluşturmalısınız. Kullanıcılar sayfasında &quot;Doktor&quot; rolüne sahip kullanıcıyı seçip branş ve ad/soyad bilgilerini girin.
      </p>

      {error && <p className="error" style={{ marginBottom: '1rem' }}>{error}</p>}
      {success && <p style={{ color: 'green', marginBottom: '1rem' }}>{success}</p>}

      <div style={{ marginBottom: '1rem' }}>
        <button
          type="button"
          className="btn-primary"
          onClick={() => {
            setShowForm(!showForm);
            setError('');
            setSuccess('');
          }}
        >
          {showForm ? 'İptal' : 'Yeni doktor'}
        </button>
      </div>

      {showForm && (
        <form onSubmit={handleCreate} className="card" style={{ maxWidth: '420px', marginBottom: '1.5rem', padding: '1rem' }}>
          <h3 style={{ marginTop: 0 }}>Yeni doktor kaydı</h3>
          <div className="form-grid" style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
            <label>
              Kullanıcı (Doktor rolü) *
              <select
                value={form.userId}
                onChange={(e) => setForm((f) => ({ ...f, userId: Number(e.target.value) }))}
                required
              >
                <option value={0}>-- Doktor kullanıcısı seçin --</option>
                {doctorUsers.map((u) => (
                  <option key={u.id} value={u.id}>
                    {u.username} ({u.roleName})
                  </option>
                ))}
              </select>
            </label>
            {doctorUsers.length === 0 && (
              <p className="error">Kullanıcılar sayfasında önce &quot;Doktor&quot; rolüne sahip bir kullanıcı oluşturun.</p>
            )}
            <label>
              Branş *
              <select
                value={form.branchId}
                onChange={(e) => setForm((f) => ({ ...f, branchId: Number(e.target.value) }))}
                required
              >
                <option value={0}>-- Branş seçin --</option>
                {branches.map((b) => (
                  <option key={b.id} value={b.id}>
                    {b.name}
                  </option>
                ))}
              </select>
            </label>
            <label>
              Ad *
              <input
                type="text"
                value={form.firstName}
                onChange={(e) => setForm((f) => ({ ...f, firstName: e.target.value }))}
                placeholder="Ad"
                required
              />
            </label>
            <label>
              Soyad *
              <input
                type="text"
                value={form.lastName}
                onChange={(e) => setForm((f) => ({ ...f, lastName: e.target.value }))}
                placeholder="Soyad"
                required
              />
            </label>
            <label>
              Ünvan
              <input
                type="text"
                value={form.title}
                onChange={(e) => setForm((f) => ({ ...f, title: e.target.value }))}
                placeholder="Örn: Uzm. Dr."
              />
            </label>
            <label>
              Telefon
              <input
                type="text"
                value={form.phone}
                onChange={(e) => setForm((f) => ({ ...f, phone: e.target.value }))}
                placeholder="Telefon"
              />
            </label>
          </div>
          <div style={{ marginTop: '1rem', display: 'flex', gap: '0.5rem' }}>
            <button type="submit" className="btn-primary" disabled={submitting}>
              {submitting ? 'Kaydediliyor...' : 'Kaydet'}
            </button>
            <button type="button" onClick={() => setShowForm(false)}>
              İptal
            </button>
          </div>
        </form>
      )}

      <div className="card">
        <h3 style={{ marginTop: 0 }}>Kayıtlı doktorlar</h3>
        {list.length === 0 ? (
          <p>Henüz doktor kaydı yok. &quot;Yeni doktor&quot; ile ekleyin.</p>
        ) : (
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr>
                <th style={{ textAlign: 'left', padding: '0.5rem', borderBottom: '1px solid #ddd' }}>Ad Soyad</th>
                <th style={{ textAlign: 'left', padding: '0.5rem', borderBottom: '1px solid #ddd' }}>Branş</th>
                <th style={{ textAlign: 'left', padding: '0.5rem', borderBottom: '1px solid #ddd' }}>Telefon</th>
              </tr>
            </thead>
            <tbody>
              {list.map((d) => (
                <tr key={d.id}>
                  <td style={{ padding: '0.5rem', borderBottom: '1px solid #eee' }}>
                    {d.title ? `${d.title} ` : ''}{d.firstName} {d.lastName}
                  </td>
                  <td style={{ padding: '0.5rem', borderBottom: '1px solid #eee' }}>{d.branchName ?? '-'}</td>
                  <td style={{ padding: '0.5rem', borderBottom: '1px solid #eee' }}>{d.phone ?? '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}
