import { useAuth } from '../context/AuthContext';

const roleLabels: Record<string, string> = {
  Admin: 'Sistem Yöneticisi',
  Doctor: 'Doktor',
  Secretary: 'Sekreter',
  LabPersonnel: 'Laboratuvar Personeli',
  Veznedar: 'Veznedar',
};

export default function Dashboard() {
  const { user } = useAuth();
  const roleLabel = user?.role ? roleLabels[user.role] ?? user.role : '';

  return (
    <div className="page">
      <h2>Ana Sayfa</h2>
      <p>Hoş geldiniz, <strong>{user?.username}</strong> ({roleLabel}).</p>
      <p>Yetkinize uygun modüllere üst menüden erişebilirsiniz.</p>
    </div>
  );
}
