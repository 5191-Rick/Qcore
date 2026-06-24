import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getActiveAppointmentsApi } from '../../../api/registerAppointment';
//import TopPanelLayout from '../../../components/layout/TopPanelLayout';
import AppointmentHeader from '../../../components/layout/AppointmentHeader';
//import { Settings2, Plus, CalendarClock } from 'lucide-react'; // Clean icon imports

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
    <div className="min-h-screen pt-1">
      <AppointmentHeader showLogout />
      {/* top panel logo & logout */}
      {/* <TopPanelLayout showLogout /> */}
      {/* Header */}
      <div className="pt-[80px]">
        {/* <h1 className="text-2xl font-bold text-center text-gray-500">Appointment Dashboard</h1> */}
        <h1 
          className="text-2xl font-bold text-center tracking-tight text-slate-500/90 select-none"
          style={{
            textShadow: '0px 1px 1px rgba(255, 255, 255, 0.9), 0px -0.5px 0px rgba(0, 0, 0, 0.15)'
          }}
        >
          Appointment Dashboard
        </h1>
      </div>

      <div className="p-3">
        <div className="flex justify-end mb-3">
          <button
            onClick={handleMakeAppointment}
            className="stn-primary-btn font-medium py-2.5 px-5 rounded-lg transition duration-200 flex items-center justify-center gap-2"
          >
            <svg
              className="w-4 h-4"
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
            <span>New Appointment</span>
          </button>
        </div>

        <div className="mt-3">
          <h2 className="text-gray-500 text-xl font-bold mb-4">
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
                  className="bg-white rounded-xl shadow-sm p-5 border border-slate-200 hover:border-slate-300 transition flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4"
                >
                  {/* Left Column: Information Stack */}
                  <div className="flex flex-col gap-3 sm:gap-2">
                    <div>
                      <p className="text-xs font-semibold text-slate-400 uppercase tracking-wider">Appointment Time</p>
                      <p className="text-base font-bold text-slate-800">
                        {formatDateTime(appointment.timeslot)}
                      </p>
                    </div>
                    <div>
                      <p className="text-xs font-semibold text-slate-400 uppercase tracking-wider">Service Name</p>
                      <p className="text-base font-medium text-slate-700">
                        {appointment.serviceName}
                      </p>
                    </div>
                  </div>

                  {/* Right Column: Clean Floating Action Button */}
                  <div className="flex items-center sm:justify-end border-t pt-3 sm:pt-0 sm:border-none border-slate-100">
                    <button
                      onClick={() => handleManageAppointment(appointment.guid)}
                      className="cursor-pointer h-10 px-4 bg-slate-50 hover:bg-[#0034a2] text-slate-700 hover:text-white border border-slate-200 hover:border-[#0034a2] text-sm font-semibold rounded-lg transition-all duration-200 flex items-center justify-center gap-1.5 shadow-sm group"
                    >
                      <span>Manage</span>
                    </button>
                  </div>
                </div>
              ))}

              <div className="bg-blue-50 border-l-4 border-blue-500 rounded-lg p-4 flex items-start gap-3">
                <div>
                  <p className="text-sm font-semibold text-blue-800 mb-1">
                    Important
                  </p>
                  <p className="text-sm text-blue-700">
                    Click on "Manage" to check in, reschedule or cancel your appointment.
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