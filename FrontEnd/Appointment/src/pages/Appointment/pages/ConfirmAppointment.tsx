import React, { useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useMutation, useQuery } from '@tanstack/react-query';
import { getAppointmentServiceListApi, confirmAppointmentApi } from '../../../api/registerAppointment';
import { toast } from 'react-toastify';

const ConfirmAppointment: React.FC = () => {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const serviceGuid = searchParams.get('serviceGuid') || '';
  const dateParam = searchParams.get('date') || '';
  const timeSlot = searchParams.get('timeSlot') || '';

  const selectedDate = dateParam ? new Date(dateParam) : null;

  const { data: serviceList } = useQuery({
    queryKey: ['appointmentServiceList'],
    queryFn: () => getAppointmentServiceListApi(jwtToken),
    refetchOnWindowFocus: false
  });

  const selectedService = serviceList?.find(s => s.guid === serviceGuid);

  const confirmAppointmentMutation = useMutation({
    mutationFn: () => confirmAppointmentApi(jwtToken, serviceGuid, timeSlot),
    onSuccess: (response) => {
      sessionStorage.setItem('appointmentGuid', response.guid);
      toast.success('Appointment confirmed successfully!');
      navigate('/Appointment/Manage-Appointment');
    },
    onError: (error: any) => {
      console.error('Failed to confirm appointment:', error);
      toast.error(error?.response?.data?.message || 'Failed to confirm appointment. Please try again.');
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

  const formatDate = (date: Date): string => {
    return date.toLocaleDateString('en-US', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  };

  const handleConfirmBooking = () => {
    confirmAppointmentMutation.mutate();
  };

  const handleBack = () => {
    navigate(-1); 
  };

  useEffect(() => {
    if (!serviceGuid || !dateParam || !timeSlot) {
      toast.error('Missing appointment information. Please start over.');
      navigate('/Appointment/Select-Service');
    }
  }, [serviceGuid, dateParam, timeSlot]);

  if (!selectedDate) {
    return null; 
  }

  return (
    <div className="min-h-screen bg-white">
      <div className="bg-blue-500 text-white py-6 px-6 shadow-lg">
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
                  {selectedService?.name || 'Loading...'}
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div>
                <p className="text-sm text-gray-600">Date</p>
                <p className="font-semibold text-gray-900">
                  {formatDate(selectedDate)}
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3">
              <div>
                <p className="text-sm text-gray-600">Time</p>
                <p className="font-semibold text-gray-900">
                  {formatTime(timeSlot)}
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
          disabled={confirmAppointmentMutation.isPending}
          className="w-full bg-blue-500 hover:bg-blue-600 text-white font-semibold py-4 rounded-lg transition mb-3 disabled:opacity-50 disabled:cursor-not-allowed"
        >
          {confirmAppointmentMutation.isPending ? 'Confirming...' : 'Confirm Booking'}
        </button>

        <button
          onClick={handleBack}
          disabled={confirmAppointmentMutation.isPending}
          className="w-full bg-gray-200 hover:bg-gray-300 text-gray-800 font-semibold py-3 rounded-lg transition disabled:opacity-50"
        >
          Back
        </button>
      </div>
    </div>
  );
};

export default ConfirmAppointment;