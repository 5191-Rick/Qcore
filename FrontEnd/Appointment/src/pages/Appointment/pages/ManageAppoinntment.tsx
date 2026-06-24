import React, { useEffect, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useMutation, useQuery } from '@tanstack/react-query';
import { getAppointmentJwt, getAppointmentDetailsViaJwtApi, cancelAppointmentApi, checkInAppointmentApiViaJwtApi } from '../../../api/registerAppointment';
import { toast } from 'react-toastify';
import { Copy, XCircle, Pencil } from 'lucide-react';
import { config } from '../../../config';
//import TopPanelLayout from '../../../components/layout/TopPanelLayout';
import AppointmentHeader from '../../../components/layout/AppointmentHeader';

const ManageAppointment: React.FC = () => {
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

  const cancelMutation = useMutation({
    mutationFn: () => cancelAppointmentApi(jwtToken),
    onSuccess: () => {
      sessionStorage.removeItem('appointmentGuid');
      localStorage.removeItem(`appointmentJwt`);
      toast.success('Your appointment have been canceled successfully')
      navigate('/Appointment/Dashboard');
    },
    onError: () => {
      toast.error('Failed to cancel appointment.');
    },
  });

  const checkInMutation = useMutation({
    mutationFn: () => checkInAppointmentApiViaJwtApi(jwtToken),
    onSuccess: (data) => {
      window.location.href = `${config.eKioskUrl}/eticketGreeter?queueGuid=${data.guid}`;
    },
    onError: () => {
      toast.error('Failed to check in to appointment.')
    },
  }

  )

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

  const handleCancel = () => {
    if (window.confirm('Are you sure you want to cancel this appointment?')) {
      cancelMutation.mutate();
    }
  };

  const handleEdit = () => {
    navigate('/Appointment/Edit-Appointment');
  };

  const handleCheckIn = () => {
    checkInMutation.mutate();
  };

  const handleBackToDashboard = () => {
    navigate('/Appointment/');
  };

  // copy link . this method can only for https site.
  /* const handleCopyLink = () => {
    const baseUrl = window.location.origin;
    const managementLink = `${baseUrl}/Appointment/Manage-Appointment?guid=${apptGuid}`;

    navigator.clipboard.writeText(managementLink)
      .then(() => {
        toast.success('Appointment link copied to clipboard!');
      })
      .catch(() => {
        toast.error('Failed to copy link. Please try again.');
      });
  }; */

  //new method also work for ip with http url & https
  const handleCopyLink = async () => {
    const baseUrl = window.location.origin;
    const managementLink = `${baseUrl}/Appointment/Manage-Appointment?guid=${apptGuid}`;

    try {
      if (navigator.clipboard?.writeText) {
        await navigator.clipboard.writeText(managementLink);
      } else {
        const textarea = document.createElement('textarea');
        textarea.value = managementLink;

        textarea.style.position = 'fixed';
        textarea.style.left = '-9999px';

        document.body.appendChild(textarea);
        textarea.focus();
        textarea.select();

        const success = document.execCommand('copy');

        document.body.removeChild(textarea);

        if (!success) {
          throw new Error('Copy command failed');
        }
      }

      toast.success('Appointment link copied to clipboard!');
    } catch (err) {
      console.error(err);
      toast.error('Failed to copy link.');
    }
  };

  const isLoading = isLoadingJwt || isLoadingDetails;

  return (
    <div className="min-h-screen pt-1">
      <AppointmentHeader showLogout />
      {/* top panel logo & logout */}
      {/* <TopPanelLayout /> */}
      {/* Header */}
      <div className="pt-[80px]">
        <h1 className="text-2xl font-bold text-center text-gray-500">Manage Appointment</h1>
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
            <div className="mb-4">
              <button
                onClick={() => navigate('/Appointment/Dashboard')}
                className="stn-secondary-btn flex items-center gap-2"
              >
                <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
                </svg>
                <span>Back to Dashboard</span>
              </button>
            </div>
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

                    {appointmentDetails.canBeCanceled && (
                      <div className="grid grid-cols-3 gap-3 mt-4">
                        <button
                          onClick={handleCancel}
                          disabled={cancelMutation.isPending}
                          className="h-11 bg-red-600 hover:bg-red-700 text-white rounded-lg font-medium transition flex items-center justify-center gap-2 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed px-4"
                        >
                          {cancelMutation.isPending ? (
                            '...'
                          ) : (
                            <div className="flex items-center gap-2 justify-center">
                              <XCircle className="w-4 h-4 shrink-0" />
                              <span className="whitespace-nowrap">Cancel</span>
                            </div>
                          )}

                        </button>

                        <button
                          onClick={handleCopyLink}
                          className="h-11 bg-gray-100 hover:bg-gray-200 text-gray-700 rounded-lg font-medium transition flex items-center justify-center gap-2 cursor-pointer"
                        >
                          <div className="flex items-center gap-2 justify-center">
                            <Copy className="w-4 h-4 shrink-0" />
                            <span className="whitespace-nowrap">Copy Link</span>
                          </div>
                        </button>

                        <button
                          onClick={handleEdit}
                          className="h-11 bg-[#0034a2] hover:bg-[#002b85] text-white rounded-lg font-medium transition flex items-center justify-center gap-2 cursor-pointer px-4"
                        >
                          <div className="flex items-center gap-2 justify-center">
                            <Pencil className="w-4 h-4 shrink-0" />
                            <span className="whitespace-nowrap">Edit</span>
                          </div>
                        </button>

                      </div>
                    )}

                    {appointmentDetails.canCheckInNow && !appointmentDetails.isLateForAppointment && (
                      <button
                        className="w-full bg-green-600 hover:bg-green-700 text-white font-semibold py-3 rounded-lg transition"
                        onClick={handleCheckIn}
                        disabled={checkInMutation.isPending}
                      >
                        {checkInMutation.isPending ? 'Checking In...' : 'Check In'}
                      </button>
                    )}

                    {appointmentDetails.isLateForAppointment && (
                      <div className="bg-red-50 border-red-500 rounded-lg p-4">
                        <p className="text-sm font-semibold text-red-800 text-center">
                          You are late for your appointment. Please approach the staff for assistance.
                        </p>
                      </div>
                    )}

                    {!appointmentDetails.canBeCanceled && !appointmentDetails.isLateForAppointment && (
                      <p className="text-sm text-gray-600 text-center">
                        You can check-in 30 mins before your appointment
                      </p>
                    )}
                  </div>
                )}

                {appointmentDetails.hasCheckedIn && (
                  <div className="mt-4 pt-4 border-t border-gray-200">
                    <div className="flex items-center justify-center gap-2 text-green-600">
                      <p className="font-semibold">Checked In</p>
                    </div>
                    {appointmentDetails.checkedInTimestamp && (
                      <p className="text-sm text-gray-600 text-center mt-2">
                        Checked in at {formatDateTime(appointmentDetails.checkedInTimestamp.toString())}
                      </p>
                    )}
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

export default ManageAppointment;