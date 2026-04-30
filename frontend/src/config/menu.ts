export interface MenuItem {
  path: string;
  label: string;
  roles: string[];
  icon?: string;
}

export const menuItems: MenuItem[] = [
  { path: '/', label: 'Ana Sayfa', roles: ['Admin', 'Doctor', 'Secretary', 'LabPersonnel', 'Veznedar'] },
  { path: '/patients', label: 'Hastalar', roles: ['Admin', 'Doctor', 'Secretary', 'Veznedar'] },
  { path: '/appointments', label: 'Randevular', roles: ['Admin', 'Doctor', 'Secretary', 'Veznedar'] },
  { path: '/examination', label: 'Muayene Notu', roles: ['Doctor'] },
  { path: '/prescriptions', label: 'Reçeteler', roles: ['Doctor'] },
  { path: '/lab', label: 'Tahliller', roles: ['Admin', 'Doctor', 'Secretary', 'LabPersonnel'] },
  { path: '/doctors', label: 'Doktorlar', roles: ['Admin'] },
  { path: '/users', label: 'Kullanıcılar', roles: ['Admin'] },
  { path: '/audit', label: 'Sistem Logları', roles: ['Admin'] },
  { path: '/statistics', label: 'İstatistikler', roles: ['Admin'] },
];

export function getMenuForRole(role: string): MenuItem[] {
  return menuItems.filter((m) => m.roles.includes(role));
}
