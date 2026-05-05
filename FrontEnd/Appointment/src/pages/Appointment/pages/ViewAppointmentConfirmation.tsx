import React, { useEffect, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom'; 
import { useQuery } from '@tanstack/react-query';
import { getAppointmentJwt, getAppointmentDetailsViaJwtApi } from '../../../api/registerAppointment';
import { toast } from 'react-toastify';
import {Copy} from 'lucide-react';


const ViewConfirmAppointment: React.FC = () => {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams(); 
  const [jwtToken, setJwtToken] = useState<string>('');
  const [apptGuid, setApptGuid] = useState<string>('');

  useEffect(() => {
    const guidFromUrl = searchParams.get('guid');
    
    if (guidFromUrl) {
      setApptGuid(guidFromUrl);
      sessionStorage.setItem('appointmentGuid', guidFromUrl);
      
      window.history.replaceState({}, '', '/Appointment/Manage-Appointment');
    } else {
      const guidFromSession = sessionStorage.getItem('appointmentGuid');
      if (guidFromSession) {
        setApptGuid(guidFromSession);
      }
    }
  }, [searchParams]);

  const { data: jwtResponse, isLoading: isLoadingJwt } = useQuery({
    queryKey: ['appointmentJwt', apptGuid],
    queryFn: () => {
      return getAppointmentJwt(apptGuid);
    },
    enabled: !!apptGuid,
    refetchOnWindowFocus: false,
  });

  useEffect(() => {
    if (jwtResponse) {
      setJwtToken(jwtResponse);
      localStorage.setItem(`appointmentJwt`, jwtResponse);
    }
  }, [jwtResponse, apptGuid]);

  const { data: appointmentDetails, isLoading: isLoadingDetails } = useQuery({
    queryKey: ['appointmentDetails', jwtToken],
    queryFn: () => {
      return getAppointmentDetailsViaJwtApi(jwtToken);
    },
    enabled: !!jwtToken,
    refetchOnWindowFocus: false,
  });
  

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

  const handleBackToDashboard = () => {
    navigate('/Appointment/');
  };

   // copy link
  const handleCopyLink = () => {
  const baseUrl = window.location.origin;
  const managementLink = `${baseUrl}/Appointment/Manage-Appointment?guid=${apptGuid}`;

  const textArea = document.createElement('textarea');
  textArea.value = managementLink;
  textArea.style.position = 'fixed';
  textArea.style.opacity = '0';
  document.body.appendChild(textArea);
  textArea.focus();
  textArea.select();

  try {
    document.execCommand('copy');
    toast.success('Appointment link copied to clipboard!');
  } catch {
    toast.error('Failed to copy link. Please try again.');
  } finally {
    document.body.removeChild(textArea);
  }
};
  
  const isLoading = isLoadingJwt || isLoadingDetails;

  return (
    <div className="min-h-screen bg-white">
      <div className="bg-blue-600 text-white py-6 px-6 shadow-lg">
        <h1 className="text-2xl font-bold text-center">Appointment Confirmed</h1>
      </div>

      <div className="p-3">
        {isLoading && (
          <div className="bg-white rounded-lg shadow-md p-6 text-center">
            <p className="text-gray-500">Loading appointment details...</p>
            <p className="text-xs text-gray-400 mt-2">
              {isLoadingJwt && 'Fetching appointment token...'}
              {isLoadingDetails && 'Loading appointment info...'}
            </p>
          </div>
        )}

        {!isLoading && appointmentDetails && (
          <>
            <div className="bg-white rounded-lg shadow-md p-5 border border-gray-200 mb-4">
              <div className="space-y-3">
                {/* Appointment Details */}
                <div className="flex items-start gap-2">
                  <div className="w-full">
                    <p className="text-sm text-gray-600">Contact</p>
                    <p className="text-base font-semibold text-gray-800 mb-3">
                      {appointmentDetails.clientContact}
                    </p>

                    <p className="text-sm text-gray-600">Service Name</p>
                    <p className="text-base font-semibold text-gray-800 mb-3">
                      {appointmentDetails.serviceName}
                    </p>

                    <p className="text-sm text-gray-600">Appointment Time</p>
                    <p className="text-base font-semibold text-gray-800">
                      {formatDateTime(appointmentDetails.timeslot)}
                    </p>
                  </div>
                </div>

                 {/* <div className="mt-4">
                  <p className="text-xs font-medium text-gray-600 mb-2">URL:</p>
                  <div className="flex items-center gap-2 bg-white border border-gray-300 rounded-md p-3">
                    <input
                      type="text"
                      value={`${config.eKioskUrl}/eticketGreeter?queueGuid=${appointmentDetails.guid}`}
                      readOnly
                      className="flex-1 text-sm text-gray-700 bg-transparent outline-none"
                    />
                  </div>
                </div> */}

                {!appointmentDetails.hasCheckedIn && (
                  <div className="mt-4 pt-4 border-t border-gray-200 space-y-3">
                   <button
                        className="w-full bg-gray-100 hover:bg-gray-200 text-gray-700 font-semibold py-3 rounded-lg transition flex items-center justify-center gap-2"
                        onClick={handleCopyLink}
                        >
                        <Copy className="w-5 h-5" />
                        Copy Appointment Link
                    </button>
                  </div>
                )}
              </div>
            </div>

            <div className="bg-blue-50 border-l-4 border-blue-500 rounded-lg p-4 flex items-start gap-3 mb-4">
              <div>
                <p className="text-sm font-semibold text-blue-800 mb-1">
                  Important
                </p>
                <p className="text-sm text-blue-700">
                  Please save this link somewhere so you don't need to request OTP again if you want to check in, reschedule or cancel your appointment date.
                </p>
              </div>
            </div>
          </>
        )}

        {!apptGuid && !isLoading && (
          <div className="bg-red-50 rounded-lg shadow-md p-6 text-center">
            <p className="text-red-600">No appointment information found in session.</p>
            <button
              onClick={handleBackToDashboard}
              className="mt-4 bg-blue-500 hover:bg-blue-600 text-white font-semibold py-3 px-6 rounded-lg transition"
            >
              Back to Dashboard
            </button>
          </div>
        )}

        {!isLoading && !appointmentDetails && apptGuid && jwtToken && (
          <div className="bg-red-50 rounded-lg shadow-md p-6 text-center">
            <p className="text-red-600">Failed to load appointment details. Please try again.</p>
            <button
              onClick={handleBackToDashboard}
              className="mt-4 bg-blue-500 hover:bg-blue-600 text-white font-semibold py-3 px-6 rounded-lg transition"
            >
              Back to Dashboard
            </button>
          </div>
        )}
      </div>
    </div>
  );  
};

export default ViewConfirmAppointment;