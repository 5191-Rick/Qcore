import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getAppointmentServiceListApi } from '../../api/registerAppointment';
import AppLogo from '../../components/AppLogo';

const EditSelectServices: React.FC = () => {
  const navigate = useNavigate();
  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const { data: serviceList, isLoading: isLoadingServices, error: serviceError } = useQuery({
    queryKey: ['appointmentServiceList'],
    queryFn: () => getAppointmentServiceListApi(jwtToken),
    refetchOnWindowFocus: false
  });

  const handleServiceSelect = (serviceGuid: string) => {
    navigate(`/Appointment/Edit-Make?serviceGuid=${serviceGuid}`);
  };

  const handleBack = () => {
    navigate('/Appointment/Dashboard');
  };

  return (
    <div className="min-h-screen bg-white pt-1">
      {/* top panel logo & logout */}
      <div className="flex items-center justify-between px-3 py-1">
        {/* Left spacing */}
        <div className="w-[50px] sm:w-[140px]"></div>
        {/* Center Logo */}
        <div className="flex justify-center flex-1">
          <AppLogo />
        </div>
        {/* Right spacing */}
        <div className="w-[50px] sm:w-[140px] flex justify-end mt-4 sm:mt-7 mr-0">

        </div>
      </div>
      {/* Header */}
      <div className="stn-bluebg-banner text-white py-6 px-6 shadow-lg">
        <h1 className="text-2xl font-bold text-center">Select a Service for Appointment</h1>
      </div>

      <div className="p-6">
        {isLoadingServices && (
          <div className="text-center text-gray-600 py-8">
            Loading services...
          </div>
        )}

        {serviceError && (
          <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-4">
            Failed to load services. Please try again.
          </div>
        )}

        {serviceList && serviceList.length > 0 && (
          <div className="space-y-3">
            {serviceList.map((service) => (
              <button
                key={service.guid}
                onClick={() => handleServiceSelect(service.guid)}
                className="w-full bg-white border-2 border-gray-300 hover:border-blue-500 hover:bg-blue-50 text-left px-6 py-4 rounded-lg shadow-sm transition duration-200 flex items-center justify-between group"
              >
                <div className="flex items-center gap-3">
                  <span className="text-lg font-semibold text-gray-800">
                    {service.name}
                  </span>
                </div>
              </button>
            ))}
          </div>
        )}

        {serviceList && serviceList.length === 0 && (
          <div className="text-center text-gray-500 py-8">
            No services available at the moment.
          </div>
        )}

        <button
          onClick={handleBack}
          className="w-full mt-6 bg-gray-200 hover:bg-gray-300 text-gray-800 font-semibold py-3 rounded-lg transition duration-200"
        >
          Back
        </button>
      </div>
    </div>
  );
};

export default EditSelectServices;