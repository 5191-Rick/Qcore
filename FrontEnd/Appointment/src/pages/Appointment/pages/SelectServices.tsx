import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getAppointmentServiceListApi } from '../../../api/registerAppointment';
//import TopPanelLayout from '../../../components/layout/TopPanelLayout';
import AppointmentHeader from '../../../components/layout/AppointmentHeader';

const SelectServices: React.FC = () => {
  const navigate = useNavigate();
  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const { data: serviceList, isLoading: isLoadingServices, error: serviceError } = useQuery({
    queryKey: ['appointmentServiceList'],
    queryFn: () => getAppointmentServiceListApi(jwtToken),
    refetchOnWindowFocus: false
  });

  const handleServiceSelect = (serviceGuid: string) => {
    navigate(`/Appointment/Make?serviceGuid=${serviceGuid}`);
  };

  const handleBack = () => {
    navigate('/Appointment/Dashboard');
  };

  return (
    <div className="min-h-screen pt-1">
      <AppointmentHeader showLogout />
      {/* top panel logo & logout */}
      {/* <TopPanelLayout /> */}
      {/* Header */}
      <div className="pt-[80px]">
        <h1 className="text-2xl font-bold text-center text-gray-500">Select a Service for Appointment</h1>
      </div>
      <div className="p-5">
        <div className="mb-5">
          <button
            onClick={handleBack}
            className="stn-secondary-btn flex items-center gap-2"
          >
            {/* <span>&lt;</span> */}
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
            </svg>
            <span>Back</span>
          </button>
        </div>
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
                className="w-full text-left px-6 py-4 rounded-xl bg-white border border-slate-200 hover:border-[#0034a2] hover:bg-blue-50/40 shadow-sm hover:shadow-md transition-all duration-200 flex items-center justify-between group cursor-pointer"
              >
                <span className="text-lg font-bold text-slate-500 group-hover:text-[#0034a2] transition-colors duration-150">
                  {service.name}
                </span>
                {/* <span className="text-2xl text-gray-400 group-hover:text-[#0034a2]">
                  &gt;
                </span> */}
                <svg
                  className="w-6 h-6 ml-2 text-slate-400 group-hover:text-[#0034a2] transition-colors duration-150"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
                </svg>
              </button>
            ))}
          </div>
        )}

        {serviceList && serviceList.length === 0 && (
          <div className="text-center text-gray-500 py-8">
            No services available at the moment.
          </div>
        )}
      </div>
    </div>
  );
};

export default SelectServices;