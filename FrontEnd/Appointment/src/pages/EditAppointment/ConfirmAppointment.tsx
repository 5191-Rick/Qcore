import React, { useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useMutation, useQuery } from '@tanstack/react-query';
import { getReservationDetailsApi, confirmReservationApi } from '../../api/registerAppointment';
import { toast } from 'react-toastify';
import AppLogo from '../../components/AppLogo'

const ConfirmEditAppointment: React.FC = () => {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const reservationGuid = searchParams.get('reservationGuid') || '';
  //const appointmentGuid = sessionStorage.getItem('appointmentGuid') || '';


  const { data: reservationDetails, isLoading, isError } = useQuery({
    queryKey: ['reservationDetails', reservationGuid],
    queryFn: () => getReservationDetailsApi(jwtToken, reservationGuid),
    enabled: !!reservationGuid,
    refetchOnWindowFocus: false,
    retry: 1,
  });

  const confirmReservationMutation = useMutation({
    mutationFn: () => confirmReservationApi(jwtToken, reservationGuid),
    onSuccess: (response) => {
      sessionStorage.setItem('appointmentGuid', response.guid);
      toast.success('Appointment updated successfully!');
      //navigate('/Appointment/View-Confirmed-Appointment');
      navigate('/Appointment/Manage-Appointment');
    },
    onError: (error: any) => {
      console.error('Failed to update reservation:', error);
      toast.error(error?.response?.data?.message || 'Failed to update appointment. Please try again.');
    },
  });

  const formatTime = (timestamp: string): string => {
    const date = new Date(timestamp);
    const hours = date.getHours();
    const minutes = date.getMinutes();
    const ampm = hours >= 12 ? 'PM' : 'AM';
    const displayHours = hours % 12 || 12;
    const displayMinutes = minutes.toString().padStart(2, '0');

    return `${displayHours}:${displayMinutes} ${ampm}`;
  };

  const formatDate = (dateString: string): string => {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  };

  const handleConfirmBooking = () => {
    confirmReservationMutation.mutate();
  };

  const handleBack = () => {
    navigate(-1);
  };

  useEffect(() => {
    if (!reservationGuid) {
      toast.error('Missing reservation information. Please start over.');
      navigate('/Appointment/Select-Service');
    }
  }, [reservationGuid, navigate]);

  useEffect(() => {
    if (isError) {
      toast.error('Failed to load reservation details. Please try again.');
      navigate('/Appointment/Select-Service');
    }
  }, [isError, navigate]);

  if (isLoading) {
    return (
      <div className="min-h-screen bg-white pt-1">
        <AppLogo />
        <div className="text-white py-6 px-6 shadow-lg stn-bluebg-banner">
          <h1 className="text-2xl font-bold text-center">Confirm Appointment</h1>
        </div>
        <div className="p-6">
          <div className="text-center text-gray-600 py-4">
            Loading reservation details...
          </div>
        </div>
      </div>
    );
  }

  if (!reservationDetails) {
    return null;
  }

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
        <h1 className="text-2xl font-bold text-center">Confirm Appointment</h1>
      </div>

      <div className="p-6">
        <div className="bg-gray-50 rounded-lg p-6 mb-6 shadow-sm">
          <h2 className="text-lg font-semibold text-gray-800 mb-4">Appointment Details</h2>

          <div className="space-y-4">
            <div className="flex items-start gap-3">
              <div>
                <p className="text-sm text-gray-600">Service</p>
                <p className="font-semibold text-gray-900">
                  {reservationDetails.serviceName || 'N/A'}
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div>
                <p className="text-sm text-gray-600">Date</p>
                <p className="font-semibold text-gray-900">
                  {reservationDetails.timeslot ? formatDate(reservationDetails.timeslot) : 'N/A'}
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div>
                <p className="text-sm text-gray-600">Time</p>
                <p className="font-semibold text-gray-900">
                  {reservationDetails.timeslot ? formatTime(reservationDetails.timeslot) : 'N/A'}
                </p>
              </div>
            </div>
          </div>
        </div>

        <div className="bg-blue-50 border-l-4 border-blue-500 p-4 mb-6">
          <div className="flex items-start gap-3">
            <div>
              <p className="text-sm font-medium text-blue-800">Important</p>
              <p className="text-sm text-blue-700 mt-1">
                Please arrive 30 minutes before your scheduled appointment time.
              </p>
            </div>
          </div>
        </div>

        <button
          onClick={handleConfirmBooking}
          disabled={confirmReservationMutation.isPending}
          className="w-full stn-bluebg-btn hover:bg-blue-600 text-white font-semibold py-4 rounded-lg transition mb-3 disabled:opacity-50 disabled:cursor-not-allowed"
        >
          {confirmReservationMutation.isPending ? 'Confirming...' : 'Confirm Booking'}
        </button>

        <button
          onClick={handleBack}
          disabled={confirmReservationMutation.isPending}
          className="w-full bg-gray-200 hover:bg-gray-300 text-gray-800 font-semibold py-3 rounded-lg transition disabled:opacity-50"
        >
          Back
        </button>
      </div>
    </div>
  );
};

export default ConfirmEditAppointment;