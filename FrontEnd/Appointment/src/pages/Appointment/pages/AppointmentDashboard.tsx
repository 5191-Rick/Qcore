import React from 'react';
import { useNavigate } from 'react-router-dom';
import { getActiveAppointmentsApi } from '../../../api/registerAppointment';
import { AppointmentDetailsResponse } from '../../../types/RegisterAppointment'; 

const AppointmentDashboard: React.FC = () => {
  const navigate = useNavigate();

  const handleMakeAppointment = () => {
    navigate('/Make-Appointment');
  };

  return (
    <div className="min-h-screen bg-white">
      <div className="bg-blue-600 text-white py-6 px-6 shadow-lg">
        <h1 className="text-2xl font-bold text-center">Appointment Dashboard</h1>
      </div>

      <div className="p-6">
        <button
          onClick={handleMakeAppointment}
          className="w-full bg-white text-blue-600 font-semibold py-4 px-6 rounded-lg shadow-lg hover:bg-blue-50 transition duration-200 flex items-center justify-center gap-2"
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

        {/* Existing Appointments Section*/}
        <div className="mt-8">
          <h2 className="text-black text-xl font-semibold mb-4">Existing Appointment(s)</h2>
          <div className="bg-white rounded-lg shadow-md p-6 text-center">
            <p className="text-gray-500">No appointment(s) yet</p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AppointmentDashboard;