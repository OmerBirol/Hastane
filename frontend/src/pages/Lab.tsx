import { useState, useEffect } from 'react';
import { useAuth } from '../context/AuthContext';
import { labApi, patientsApi } from '../api/client';
import type { LabRequestDto, LabTestTypeDto, PatientDto } from '../api/client';

export default function Lab() {
  const { hasRole } = useAuth();
  const isSecretary = hasRole('Secretary') || hasRole('Admin');
  const isLabPersonnel = hasRole('LabPersonnel') || hasRole('Admin');
  const isDoctor = hasRole('Doctor');

  const [list, setList] = useState<LabRequestDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [tcSearch, setTcSearch] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  // Secretary: tahlil isteği formu — sadece hasta + tahlil türü
  const [showForm, setShowForm] = useState(false);
  const [patients, setPatients] = useState<PatientDto[]>([]);
  const [testTypes, setTestTypes] = useState<LabTestTypeDto[]>([]);
  const [form, setForm] = useState({ patientId: 0, testTypeIds: [] as number[], notes: '' });
  const [submitting, setSubmitting] = useState(false);

  // Lab personel: sonuç girişi
  const [resultForm, setResultForm] = useState<{ itemId: number; resultValue: string; resultUnit: string; referenceRange: string } | null>(null);
  const [resultSubmitting, setResultSubmitting] = useState(false);

  const statusText = (status?: string) => {
    switch (status) {
      case 'PENDING':
        return 'Bekliyor';
      case 'IN_PROGRESS':
        return 'İşleniyor';
      case 'COMPLETED':
        return 'Sonuçlandı';
      case 'CANCELLED':
        return 'İptal';
      default:
        return status || '-';
    }
  };

  const loadList = () => {
    setLoading(true);
    setError('');
    if (isDoctor) {
      labApi.getMy(tcSearch.trim() || undefined).then(({ data }) => setList(data)).catch((e) => setError(e.response?.data?.error || 'Yüklenemedi')).finally(() => setLoading(false));
    } else if (isSecretary) {
      labApi.getAll().then(({ data }) => setList(data)).catch((e) => setError(e.response?.data?.error || 'Yüklenemedi')).finally(() => setLoading(false));
    } else {
      labApi.getPending().then(({ data }) => setList(data)).catch((e) => setError(e.response?.data?.error || 'Yüklenemedi')).finally(() => setLoading(false));
    }
  };

  useEffect(() => { loadList(); }, [isDoctor, tcSearch]);

  useEffect(() => {
    if (!showForm || !isSecretary) return;
    Promise.all([patientsApi.search('', 0, 200), labApi.getTestTypes()])
      .then(([p, t]) => { setPatients(p.data); setTestTypes(t.data); })
      .catch(() => setError('Listeler yüklenemedi'));
  }, [showForm, isSecretary]);

  const handleCreateRequest = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    if (!form.patientId || form.testTypeIds.length === 0) {
      setError('Hasta seçin ve en az bir tahlil türü işaretleyin.');
      return;
    }
    setSubmitting(true);
    try {
      await labApi.createRequest({
        patientId: form.patientId,
        testTypeIds: form.testTypeIds,
        notes: form.notes || undefined,
      });
      setSuccess('Tahlil isteği oluşturuldu.');
      setForm({ patientId: 0, testTypeIds: [], notes: '' });
      setShowForm(false);
      loadList();
    } catch (err: unknown) {
      const msg = err && typeof err === 'object' && 'response' in err ? (err as { response?: { data?: { error?: string } } }).response?.data?.error : 'İstek oluşturulamadı';
      setError(String(msg));
    } finally {
      setSubmitting(false);
    }
  };

  const handleEnterResult = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!resultForm) return;
    setResultSubmitting(true);
    try {
      await labApi.enterResult({
        labRequestItemId: resultForm.itemId,
        resultValue: resultForm.resultValue || undefined,
        resultUnit: resultForm.resultUnit || undefined,
        referenceRange: resultForm.referenceRange || undefined,
      });
      setSuccess('Sonuç kaydedildi.');
      setResultForm(null);
      loadList();
    } catch (err: unknown) {
      const msg = err && typeof err === 'object' && 'response' in err ? (err as { response?: { data?: { error?: string } } }).response?.data?.error : 'Kaydedilemedi';
      setError(String(msg));
    } finally {
      setResultSubmitting(false);
    }
  };

  if (loading && list.length === 0) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Tahliller</h2>
      {isDoctor && (
        <p className="muted" style={{ marginBottom: '0.5rem' }}>Hastalarınıza ait tahlil istekleri ve sonuçlar. TC Kimlik No ile filtreleyebilirsiniz.</p>
      )}
      {error && <p className="error" style={{ marginBottom: '1rem' }}>{error}</p>}
      {success && <p style={{ color: 'green', marginBottom: '1rem' }}>{success}</p>}

      {isSecretary && (
        <div style={{ marginBottom: '1rem' }}>
          <button type="button" className="btn-primary" onClick={() => { setShowForm(!showForm); setError(''); setSuccess(''); }}>
            {showForm ? 'İptal' : 'Tahlil isteği oluştur'}
          </button>
        </div>
      )}

      {showForm && isSecretary && (
        <form onSubmit={handleCreateRequest} className="card" style={{ maxWidth: '480px', marginBottom: '1.5rem', padding: '1rem' }}>
          <h3 style={{ marginTop: 0 }}>Tahlil isteği</h3>
          <p className="muted" style={{ marginBottom: '0.75rem' }}>Hasta ve istenen tahlil türlerini seçin.</p>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
            <label>Hasta *</label>
            <select value={form.patientId} onChange={(e) => setForm((f) => ({ ...f, patientId: Number(e.target.value) }))} required>
              <option value={0}>-- Hasta seçin --</option>
              {patients.map((p) => <option key={p.id} value={p.id}>{p.firstName} {p.lastName} ({p.identityNumber})</option>)}
            </select>
            <label>Tahlil türleri *</label>
            <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.5rem' }}>
              {testTypes.map((t) => (
                <label key={t.id} style={{ display: 'flex', alignItems: 'center', gap: '0.25rem' }}>
                  <input type="checkbox" checked={form.testTypeIds.includes(t.id)} onChange={(e) => setForm((f) => ({ ...f, testTypeIds: e.target.checked ? [...f.testTypeIds, t.id] : f.testTypeIds.filter((id) => id !== t.id) }))} />
                  {t.name}
                </label>
              ))}
            </div>
            <label>Not</label>
            <input type="text" value={form.notes} onChange={(e) => setForm((f) => ({ ...f, notes: e.target.value }))} placeholder="İsteğe bağlı" />
          </div>
          <div style={{ marginTop: '1rem', display: 'flex', gap: '0.5rem' }}>
            <button type="submit" className="btn-primary" disabled={submitting}>{submitting ? 'Kaydediliyor...' : 'Oluştur'}</button>
            <button type="button" onClick={() => setShowForm(false)}>İptal</button>
          </div>
        </form>
      )}

      {isDoctor && (
        <input type="text" placeholder="TC Kimlik No ile ara..." value={tcSearch} onChange={(e) => setTcSearch(e.target.value)} className="search-input" style={{ marginBottom: '1rem' }} />
      )}

      <table className="data-table">
        <thead>
          <tr>
            <th>Hasta</th>
            <th>Tarih</th>
            <th>Durum</th>
            <th>Testler / Sonuçlar</th>
            {isLabPersonnel && <th>İşlem</th>}
          </tr>
        </thead>
        <tbody>
          {list.map((r) => (
            <tr key={r.id}>
              <td>{r.patientName ?? '-'}</td>
              <td>{r.requestDate?.slice(0, 16)}</td>
              <td>{statusText(r.status)}</td>
              <td>
                {r.items?.map((i) => (
                  <div key={i.id} style={{ marginBottom: '0.25rem' }}>
                    <strong>{i.testName ?? `Test #${i.id}`}</strong>
                    {i.result
                      ? ` → ${i.result.resultValue ?? ''} ${i.result.resultUnit ?? ''} ${i.result.referenceRange ? `(Ref: ${i.result.referenceRange})` : ''}`
                      : ' — Bekliyor'}
                  </div>
                ))}
              </td>
              {isLabPersonnel && (
                <td>
                  {r.items?.map((i) => (
                    <div key={i.id}>
                      {!i.result || i.result.status !== 'COMPLETED' ? (
                        <button type="button" className="btn-primary" style={{ marginRight: '0.5rem', marginBottom: '0.25rem' }} onClick={() => setResultForm({ itemId: i.id, resultValue: '', resultUnit: '', referenceRange: '' })}>
                          Sonuç gir ({i.testName ?? i.id})
                        </button>
                      ) : (
                        <button type="button" onClick={() => setResultForm({ itemId: i.id, resultValue: i.result?.resultValue ?? '', resultUnit: i.result?.resultUnit ?? '', referenceRange: i.result?.referenceRange ?? '' })}>Düzenle</button>
                      )}
                    </div>
                  ))}
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
      {list.length === 0 && <p>{isDoctor ? 'Tahlil kaydı yok veya TC ile eşleşme yok.' : 'Tahlil kaydı yok.'}</p>}

      {resultForm && (
        <form onSubmit={handleEnterResult} className="card" style={{ position: 'fixed', top: '50%', left: '50%', transform: 'translate(-50%, -50%)', padding: '1.5rem', zIndex: 10, background: '#fff', boxShadow: '0 4px 20px rgba(0,0,0,0.2)' }}>
          <h3 style={{ marginTop: 0 }}>Sonuç gir</h3>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem', minWidth: '280px' }}>
            <label>Sonuç değeri</label>
            <input type="text" value={resultForm.resultValue} onChange={(e) => setResultForm((f) => f ? { ...f, resultValue: e.target.value } : null)} placeholder="örn: 5.2" />
            <label>Birim</label>
            <input type="text" value={resultForm.resultUnit} onChange={(e) => setResultForm((f) => f ? { ...f, resultUnit: e.target.value } : null)} placeholder="örn: mg/dL" />
            <label>Referans aralığı</label>
            <input type="text" value={resultForm.referenceRange} onChange={(e) => setResultForm((f) => f ? { ...f, referenceRange: e.target.value } : null)} placeholder="örn: 3.5-5.5" />
          </div>
          <div style={{ marginTop: '1rem', display: 'flex', gap: '0.5rem' }}>
            <button type="submit" className="btn-primary" disabled={resultSubmitting}>{resultSubmitting ? 'Kaydediliyor...' : 'Kaydet'}</button>
            <button type="button" onClick={() => setResultForm(null)}>İptal</button>
          </div>
        </form>
      )}
    </div>
  );
}
