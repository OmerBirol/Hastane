import { useState, useEffect } from 'react';
import { auditApi } from '../api/client';
import type { AuditLogDto } from '../api/client';

export default function AuditLogs() {
  const [list, setList] = useState<AuditLogDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    auditApi.getLogs({ skip: 0, take: 100 }).then(({ data }) => setList(data)).finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="page"><p>Yükleniyor...</p></div>;

  return (
    <div className="page">
      <h2>Sistem Logları</h2>
      <table className="data-table">
        <thead>
          <tr>
            <th>Tarih</th>
            <th>Kullanıcı</th>
            <th>İşlem</th>
            <th>Varlık</th>
          </tr>
        </thead>
        <tbody>
          {list.map((a) => (
            <tr key={a.id}>
              <td>{a.createdAt?.slice(0, 19)}</td>
              <td>{a.username ?? '-'}</td>
              <td>{a.action}</td>
              <td>{a.entityType} {a.entityId ?? ''}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
