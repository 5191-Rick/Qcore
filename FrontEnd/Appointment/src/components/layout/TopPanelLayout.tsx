import React from 'react';
import { useNavigate } from 'react-router-dom';
import AppLogo from '../AppLogo';

interface TopPanelLayoutProps {
  showLogout?: boolean;
}

const TopPanelLayout: React.FC<TopPanelLayoutProps> = ({
  showLogout = false,
}) => {
  const navigate = useNavigate();

  const handleLogout = () => {
    localStorage.removeItem('RegisterAppointmentToken');
    sessionStorage.removeItem('appointmentGuid');

    navigate('/Appointment/');
  };

  return (

    <div className="flex items-center justify-between px-3 py-1">
      {/* Left spacing */}
      <div
        className={`${showLogout
            ? 'w-[40px] sm:w-[120px]'
            : 'w-[50px] sm:w-[140px]'
          }`}
      ></div>

      {/* Center Logo */}
      <div className="flex justify-center flex-1">
        <AppLogo />
      </div>

      {/* Right Section */}
      <div
        className={`${showLogout
            ? 'w-[70px] sm:w-[190px] sm:mr-[-10px]'
            : 'w-[50px] sm:w-[140px]'
          } flex justify-end mt-4 sm:mt-7 mr-0`}
      >
        {showLogout && (
          <button
            onClick={handleLogout}
            className="bg-red-50 text-red-600 text-xs sm:text-sm font-medium py-1.5 sm:py-2 px-3 sm:px-9 rounded-lg border border-red-200 hover:bg-red-100 transition duration-200 cursor-pointer"
          >
            Logout
          </button>
        )}
      </div>
    </div>
  );
};

export default TopPanelLayout;