import React from 'react';
import { useNavigate } from 'react-router-dom';
import AppLogo from '../AppLogo';

interface AppointmentHeaderProps {
    showLogout?: boolean;
}

const AppointmentHeader: React.FC<AppointmentHeaderProps> = ({
    showLogout = false,
}) => {
    const navigate = useNavigate();

    const handleLogout = () => {
        localStorage.removeItem('RegisterAppointmentToken');
        sessionStorage.removeItem('appointmentGuid');

        navigate('/Appointment/');
    };

    return (
        <header className="fixed top-0 left-0 w-full h-[70px] bg-[#0034a2] z-50 shadow-sm">
            <div className="h-full flex items-center justify-between px-2.5 sm:px-4">

                {/* LEFT - Logo */}
                <div className="pt-2">
                    <AppLogo />
                </div>

                {/* RIGHT - Logout */}
                <div>
                    {showLogout && (
                        <button
                            onClick={handleLogout}
                            className="cursor-pointer text-white/90 text-sm font-medium py-2 px-4 sm:px-6 rounded-md bg-white/15 hover:bg-white/20 border border-white/10 hover:border-white/20 transition-all duration-200"
                        >
                            Logout
                        </button>
                    )}
                </div>

            </div>
        </header>
    );
};

export default AppointmentHeader;