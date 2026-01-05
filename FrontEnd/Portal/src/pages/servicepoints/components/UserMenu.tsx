import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaUserCircle, FaChevronDown } from 'react-icons/fa';
import { logoutApi } from '../../../api/CredentialApi';

interface UserDropdownProps {
  username: string | null;
}

const UserMenu: React.FC<UserDropdownProps> = ({ username }) => {
  const navigate = useNavigate();
  const [showUserDropdown, setShowUserDropdown] = useState(false);

  // Close dropdown when clicking outside
  useEffect(() => {
    const handleClickOutside = () => setShowUserDropdown(false); 
    if (showUserDropdown) {
      document.addEventListener('click', handleClickOutside);
      return () => document.removeEventListener('click', handleClickOutside);
    }
  }, [showUserDropdown]);

  const handleLogout = async () => {
    await logoutApi();
    localStorage.clear();
    navigate('/Login');
  };

  const handleConfiguration = () => {
    setShowUserDropdown(false);
    navigate('/select-module');
  };

  const handleResetPassword = () => {
    setShowUserDropdown(false);
    navigate('/reset-password');
  };

  return (
    <div className="relative">
      <button
        onClick={(e) => {
          e.stopPropagation();
          setShowUserDropdown(!showUserDropdown);
        }}
        className="flex items-center gap-2 px-2 py-0.2 rounded-lg hover:bg-gray-100 transition-colors cursor-pointer"
      >
        <span className="font-medium text-gray-700">{username}</span>
        <FaUserCircle size={38} className="text-gray-600" />
        <FaChevronDown 
          size={15} 
          className={`text-gray-600 transition-transform ${showUserDropdown ? 'rotate-180' : ''}`} 
        />
      </button>

      {/* Dropdown Menu */}
      {showUserDropdown && (
        <div className="absolute right-0 mt-2 w-48 bg-white border border-gray-200 rounded-lg shadow-lg py-2 z-50">
          <button 
            onClick={handleConfiguration}
            className="w-full px-4 py-2 text-left text-gray-700 hover:bg-gray-100 transition-colors cursor-pointer"
          >
            Select Module
          </button>
           <hr className="my-1 border-gray-200" />
          <button
            onClick={handleResetPassword}
            className="w-full px-4 py-2 text-left text-gray-700 hover:bg-gray-100 transition-colors cursor-pointer"
          >
            Reset Password
          </button>
          <hr className="my-1 border-gray-200" />
          <button
            onClick={handleLogout}
            className="w-full px-4 py-2 text-left text-red-600 hover:bg-gray-100 transition-colors cursor-pointer"
          >
            Logout
          </button>
        </div>
      )}
    </div>
  );
};

export default UserMenu;