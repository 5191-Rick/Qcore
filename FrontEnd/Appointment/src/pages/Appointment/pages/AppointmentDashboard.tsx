import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getActiveAppointmentsApi } from '../../../api/registerAppointment';
import AppLogo from '../../../components/AppLogo';

const AppointmentDashboard: React.FC = () => {
  const navigate = useNavigate();
  const [showAll, setShowAll] = useState(false);

  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const { data: appointments, isLoading, error } = useQuery({
    queryKey: ['activeAppointments'],
    queryFn: () => getActiveAppointmentsApi(jwtToken),
    refetchOnWindowFocus: false,
  });

  const handleMakeAppointment = () => {
    navigate('/Appointment/Select-Service');
  };

  const handleManageAppointment = (appointmentGuid: string) => {
    sessionStorage.setItem('appointmentGuid', appointmentGuid);
    navigate('/Appointment/Manage-Appointment');
  };

  const handleViewMore = () => {
    setShowAll(true);
  };

  const handleViewLess = () => {
    setShowAll(false);
  };

  const handleLogout = () => {
    localStorage.removeItem('RegisterAppointmentToken');
    sessionStorage.removeItem('appointmentGuid');

    navigate('/Appointment/');
  };

  const formatDateTime = (isoString: string): string => {
    const date = new Date(isoString);
    const dateStr = date.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
    });
    const timeStr = date.toLocaleTimeString('en-US', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true,
    });
    return `${dateStr} at ${timeStr}`;
  };

  const displayedAppointments = showAll
    ? appointments
    : appointments?.slice(0, 4);

  const hasMoreAppointments = appointments && appointments.length > 4;

  return (
    <div className="min-h-screen bg-white pt-1">
      {/* top panel logo & logout */}
      <div className="flex items-center justify-between px-3 py-1">
        {/* Left spacing */}
        <div className="w-[40px] sm:w-[120px]"></div>
        {/* Center Logo */}
        <div className="flex justify-center flex-1">
          <AppLogo />
        </div>
        {/* Right Logout Button */}
        <div className="w-[70px] sm:w-[190px] flex justify-end mt-4 sm:mt-7 mr-0 sm:mr-[-10px]">
          <button
            onClick={handleLogout}
            className="bg-red-50 text-red-600 text-xs sm:text-sm font-medium py-1.5 sm:py-2 px-3 sm:px-9 rounded-lg border border-red-200 hover:bg-red-100 transition duration-200 cursor-pointer"
          >
            Logout
          </button>
        </div>
      </div>
      {/* Header */}
      <div className="stn-bluebg-banner text-white py-6 px-6 shadow-lg">
        <h1 className="text-2xl font-bold text-center">Appointment Dashboard</h1>
      </div>

      <div className="p-3">
        <button
          onClick={handleMakeAppointment}
          className="w-full bg-white  font-semibold py-4 px-6 rounded-lg shadow-lg hover:bg-blue-50 transition duration-200 flex items-center justify-center gap-2 border-2 stn-blueborder-btn"
        >
          <svg
            className="w-6 h-6"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M12 4v16m8-8H4"
            />
          </svg>
          <span className="text-lg">Make New Appointment</span>
        </button>
        <div className="mt-3">
          <h2 className="text-black text-xl font-semibold mb-4">
            Existing Appointment(s)
          </h2>

          {isLoading && (
            <div className="bg-white rounded-lg shadow-md p-6 text-center">
              <p className="text-gray-500">Loading appointments...</p>
            </div>
          )}

          {error && (
            <div className="bg-red-50 rounded-lg shadow-md p-6 text-center">
              <p className="text-red-600">Failed to load appointments. Please try again.</p>
            </div>
          )}

          {!isLoading && !error && (!appointments || appointments.length === 0) && (
            <div className="bg-white rounded-lg shadow-md p-6 text-center">
              <p className="text-gray-500">No appointment(s) yet</p>
            </div>
          )}

          {!isLoading && !error && appointments && appointments.length > 0 && (
            <div className="space-y-4">
              {displayedAppointments?.map((appointment) => (
                <div
                  key={appointment.guid}
                  className="bg-white rounded-lg shadow-md p-5 border border-gray-200"
                >
                  <div className="space-y-3">
                    <div className="flex items-start gap-2">
                      <div className="w-full">
                        <p className="text-sm text-gray-600">Appointment Time</p>
                        <p className="text-base font-semibold text-gray-800 mb-3">
                          {formatDateTime(appointment.timeslot)}
                        </p>
                        <p className="text-sm text-gray-600">Service Name</p>
                        <p className="text-base font-semibold text-gray-800">
                          {appointment.serviceName}
                        </p>
                      </div>
                    </div>

                    <div className="mt-4 pt-4 border-t border-gray-200">
                      <button
                        onClick={() => handleManageAppointment(appointment.guid)}
                        className="w-full stn-bluebg-btn hover:bg-blue-600 text-white font-semibold py-3 rounded-lg transition flex items-center justify-center gap-2"
                      >
                        Manage Appointment
                      </button>
                    </div>
                  </div>
                </div>
              ))}

              <div className="bg-blue-50 border-l-4 border-blue-500 rounded-lg p-4 flex items-start gap-3">
                <div>
                  <p className="text-sm font-semibold text-blue-800 mb-1">
                    Important
                  </p>
                  <p className="text-sm text-blue-700">
                    Click on "Manage Appointment" to check in, reschedule or cancel your appointment.
                  </p>
                </div>
              </div>

              {/* View More/Less Button */}
              {hasMoreAppointments && (
                <button
                  onClick={showAll ? handleViewLess : handleViewMore}
                  className="w-full bg-gray-100 hover:bg-gray-200 text-gray-700 font-semibold py-3 rounded-lg transition"
                >
                  {showAll ? 'View Less' : `View More`}
                </button>
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default AppointmentDashboard;