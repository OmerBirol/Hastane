import { useState, useEffect } from 'react';
import { usersApi, rolesApi, doctorsApi } from '../api/client';
import type { UserDto, RoleDto, DoctorDto } from '../api/client';

export default function Users() {
  const [list, setList] = useState<UserDto[]>([]);
  const [roles, setRoles] = useState<RoleDto[]>([]);
  const [doctors, setDoctors] = useState<DoctorDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [form, setForm] = useState({ username: '', password: '', email: '', roleId: 0, assignedDoctorId: 0 });
  const [submitting, setSubmitting] = useState(false);

  const load = () => {
    setLoading(true);
    setError('');
    Promise.all([usersApi.getAll(0, 100), rolesApi.getAll(), doctorsApi.getAll()])
      .then(async ([usersRes, rolesRes, doctorsRes]) => {
        setList(usersRes.data);
        setDoctors(Array.isArray(doctorsRes.data) ? doctorsRes.data : []);
        let rolesList = Array.isArray(rolesRes.data) ? [...rolesRes.data] : [];
        const hasVeznedar = rolesList.some((r) => r.name === 'Veznedar');
        if (!hasVeznedar) {
          try {
            const veznedarRes = await rolesApi.getByName('Veznedar');
            if (veznedarRes.data) rolesList.push(veznedarRes.data);
            rolesList.sort((a, b) => a.id - b.id);
          } catch {
            // Veznedar bulunamadı, listeyi olduğu gibi bırak
          }
        }
        setRoles(rolesList);
      })
      .catch((err) => setError(err?.response?.data?.error || err?.message || 'Veriler yüklenemedi'))
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, []);
  const secretaryRole = roles.find((r) => r.name === 'Secretary');
  const isSecretaryRoleSelected = !!secretaryRole && form.roleId === secretaryRole.id;

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    if (!form.username.trim()) {
      setError('Kullanıcı adı gerekli');
      return;
    }
    if (!form.password.trim()) {
      setError('Şifre gerekli');
      return;
    }
    if (form.roleId <= 0) {
      setError('Rol seçin');
      return;
    }
    if (isSecretaryRoleSelected && form.assignedDoctorId <= 0) {
      setError('Sekreter için doktor seçin');
      return;
    }
    setSubmitting(true);
    try {
      await usersApi.create({
        username: form.username.trim(),
        password: form.password,
        email: form.email.trim() || undefined,
        roleId: form.roleId,
        assignedDoctorId: isSecretaryRoleSelected ? form.assignedDoctorId : undefined,
      });
      setSuccess('Kullanıcı oluşturuldu.');
      setForm({ username: '', password: '', email: '', roleId: 0, assignedDoctorId: 0 });
      setShowForm(false);
      load();
    } catch (err: unknown) {
      const ax = err && typeof err === 'object' && 'code' in err ? (err as { code?: string; response?: { data?: { error?: string } }; message?: string }) : null;
      const isTimeout = ax?.code === 'ECONNABORTED' || ax?.message?.includes('timeout');
      const msg = isTimeout
        ? 'İstek zaman aşımına uğradı. Sunucu yanıt vermedi (özellikle Veznedar rolünde veritabanı gecikiyor olabilir).'
        : (ax?.response?.data?.error || 'Kullanıcı oluşturulamadı');
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Kullanıcılar</h2>

      {error && <p className="error" style={{ marginBottom: '1rem' }}>{error}</p>}
      {success && <p style={{ color: 'green', marginBottom: '1rem' }}>{success}</p>}

      <div style={{ marginBottom: '1rem' }}>
        <button
          type="button"
          className="btn-primary"
          onClick={() => { setShowForm(!showForm); setError(''); setSuccess(''); }}
        >
          {showForm ? 'İptal' : 'Yeni kullanıcı'}
        </button>
      </div>

      {showForm && (
        <form onSubmit={handleCreate} className="card" style={{ maxWidth: '400px', marginBottom: '1.5rem', padding: '1rem' }}>
          <h3 style={{ marginTop: 0 }}>Yeni kullanıcı</h3>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
            <label>
              Kullanıcı adı *
              <input
                type="text"
                value={form.username}
                onChange={(e) => setForm((f) => ({ ...f, username: e.target.value }))}
                placeholder="kullanici_adi"
                required
                autoComplete="off"
              />
            </label>
            <label>
              Şifre *
              <input
                type="password"
                value={form.password}
                onChange={(e) => setForm((f) => ({ ...f, password: e.target.value }))}
                placeholder="••••••••"
                required
                minLength={6}
              />
            </label>
            <label>
              E-posta
              <input
                type="email"
                value={form.email}
                onChange={(e) => setForm((f) => ({ ...f, email: e.target.value }))}
                placeholder="ornek@hastane.local"
              />
            </label>
            <label>
              Rol *
              <select
                value={form.roleId}
                onChange={(e) => setForm((f) => ({ ...f, roleId: Number(e.target.value), assignedDoctorId: 0 }))}
                required
              >
                <option value={0}>-- Rol seçin --</option>
                {roles.map((r) => (
                  <option key={r.id} value={r.id}>{r.name}</option>
                ))}
              </select>
            </label>
            {isSecretaryRoleSelected && (
              <label>
                Atanacak doktor *
                <select
                  value={form.assignedDoctorId}
                  onChange={(e) => setForm((f) => ({ ...f, assignedDoctorId: Number(e.target.value) }))}
                  required
                >
                  <option value={0}>-- Doktor seçin --</option>
                  {doctors.map((d) => (
                    <option key={d.id} value={d.id}>
                      {d.fullName ?? `${d.firstName} ${d.lastName}`}
                    </option>
                  ))}
                </select>
              </label>
            )}
            <div style={{ display: 'flex', gap: '0.5rem' }}>
              <button type="submit" disabled={submitting} className="btn-primary">
                {submitting ? 'Kaydediliyor...' : 'Oluştur'}
              </button>
              <button type="button" onClick={() => setShowForm(false)}>İptal</button>
            </div>
          </div>
        </form>
      )}

      <table className="data-table">
        <thead>
          <tr>
            <th>Kullanıcı adı</th>
            <th>E-posta</th>
            <th>Rol</th>
            <th>Aktif</th>
          </tr>
        </thead>
        <tbody>
          {list.map((u) => (
            <tr key={u.id}>
              <td>{u.username}</td>
              <td>{u.email ?? '-'}</td>
              <td>{u.roleName}</td>
              <td>{u.isActive ? 'Evet' : 'Hayır'}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
