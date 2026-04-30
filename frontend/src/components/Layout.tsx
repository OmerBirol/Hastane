import { Outlet, Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getMenuForRole } from '../config/menu';

export default function Layout() {
  const { user, logout, hasRole } = useAuth();
  const navigate = useNavigate();
  const menu = user ? getMenuForRole(user.role) : [];

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="layout">
      <header className="header">
        <h1 className="logo">HBYS</h1>
        <nav className="nav">
          {menu.map((item) => (
            <Link key={item.path} to={item.path} className="nav-link">
              {item.label}
            </Link>
          ))}
        </nav>
        <div className="user-bar">
          <span className="user-name">{user?.username}</span>
          <span className="user-role">({user?.role})</span>
          <button type="button" onClick={handleLogout} className="btn-logout">
            Çıkış
          </button>
        </div>
      </header>
      <main className="main">
        <Outlet />
      </main>
    </div>
  );
}
