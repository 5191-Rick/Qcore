import React, { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import Calendar from 'react-calendar';
import 'react-calendar/dist/Calendar.css';
import { getAppointmentServiceListApi, getOpenAppointmentListApi, confirmAppointmentApi } from '../../../api/registerAppointment';
import {  OpenAppointmentListResponse} from '../../../types/RegisterAppointment';

const MakeAppointment: React.FC = () => {
  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const [selectedService, setSelectedService] = useState<string>(''); 
  const [selectedDate, setSelectedDate] = useState<Date | null>(null);
  const [selectedTimeSlot, setSelectedTimeSlot] = useState<string>(''); 
  const [openSlotsData, setOpenSlotsData] = useState<OpenAppointmentListResponse | null>(null);

  const { data: serviceList, isLoading: isLoadingServices } = useQuery({
    queryKey: ['appointmentServiceList'],
    queryFn: () => getAppointmentServiceListApi(jwtToken),
    refetchOnWindowFocus: false
  });

  const getOpenSlotsMutation = useMutation({
    mutationFn: (serviceGuid: string) => getOpenAppointmentListApi(jwtToken, serviceGuid),
    onSuccess: (data) => {
      setOpenSlotsData(data);
      setSelectedDate(null); // Reset selected date when service changes
      setSelectedTimeSlot(''); // Reset selected time slot
    },
    onError: (error: any) => {
      console.error('Failed to fetch open slots:', error);
      alert('Failed to load available slots. Please try again.');
    },
  });

  const confirmAppointmentMutation = useMutation({
    mutationFn: () => confirmAppointmentApi(jwtToken, selectedService, selectedTimeSlot),
    onSuccess: () => { 
    // navigate('/appointmentDashboard');
    },
    onError: (error: any) => {
      console.error('Failed to confirm appointment:', error);
      alert(error?.response?.data?.message || 'Failed to confirm appointment. Please try again.');
    },
  });

  const handleServiceChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const serviceGuid = e.target.value;
    setSelectedService(serviceGuid);
    
    if (serviceGuid) {
      getOpenSlotsMutation.mutate(serviceGuid);
    } else {
      setOpenSlotsData(null);
      setSelectedDate(null);
      setSelectedTimeSlot('');
    }
  };

  const hasAvailableSlots = (date: Date): boolean => {
    if (!openSlotsData) return false;

    const dateString = date.toISOString().split('T')[0];
    return openSlotsData.openTimeSlotDates.some(slot => 
      slot.date.split('T')[0] === dateString
    );
  };

  const getTimeSlotsForDate = (date: Date) => {
    if (!openSlotsData) return [];

    const dateString = date.toISOString().split('T')[0];
    const dateData = openSlotsData.openTimeSlotDates.find(slot => 
      slot.date.split('T')[0] === dateString
    );

    return dateData?.openTimeSlots || [];
  };

  const formatTime = (timestamp: string): string => {
    const date = new Date(timestamp);
    const hours = date.getHours();
    const minutes = date.getMinutes();
    const ampm = hours >= 12 ? 'PM' : 'AM';
    const displayHours = hours % 12 || 12;
    const displayMinutes = minutes.toString().padStart(2, '0');
    
    return `${displayHours}:${displayMinutes} ${ampm}`;
  };

  const handleDateClick = (value: any) => {
    if (value instanceof Date && hasAvailableSlots(value)) {
      setSelectedDate(value);
      setSelectedTimeSlot(''); 
    }
  };

  const handleTimeSlotClick = (timestamp: string) => {
    setSelectedTimeSlot(timestamp);
  };

  const handleConfirmBooking = () => {
    if (!selectedService) {
      alert('Please select a service');
      return;
    }
    if (!selectedDate) {
      alert('Please select a date');
      return;
    }
    if (!selectedTimeSlot) {
      alert('Please select a time slot');
      return;
    }

    confirmAppointmentMutation.mutate();
  };

  const tileClassName = ({ date }: { date: Date }) => {
    const isAvailable = hasAvailableSlots(date);
    const isSelected = selectedDate && 
      date.toISOString().split('T')[0] === selectedDate.toISOString().split('T')[0];

    if (isSelected) return 'selected-date';
    if (isAvailable) return 'available-date';
    return 'unavailable-date';
  };

  const timeSlotsForSelectedDate = selectedDate ? getTimeSlotsForDate(selectedDate) : [];

  return (
    
    <div className="min-h-screen bg-white">
      <div className="bg-blue-500 text-white py-6 px-6 shadow-lg">
        <h1 className="text-2xl font-bold text-center">Book an Appointment</h1>
      </div>

     
      <div className="p-3">
        <div className="mb-2">
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Select Service
          </label>
          <select
            value={selectedService}
            onChange={handleServiceChange}
            disabled={isLoadingServices}
            className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent outline-none transition text-base"
          >
            <option value="">-- Select a service --</option>
            {serviceList?.map((service) => (
              <option key={service.guid} value={service.guid}>
                {service.name}
              </option>
            ))}
          </select>
        </div>
        <div className="mb-6">
          <div className="calendar-container">
            <Calendar
              onChange={handleDateClick}
              value={selectedDate}
              tileClassName={tileClassName}
              minDate={new Date()} // Disable past dates
              className="w-full border-none shadow-lg rounded-lg"
            />
          </div>
          <style>{`
            .calendar-container .react-calendar {
              width: 100%;
              border: none;
              font-family: inherit;
            }
            
            .react-calendar__tile {
              padding: 15px 5px;
              font-size: 14px;
            }

            /* Available dates - green background */
            .react-calendar__tile.available-date {
              background-color: #86efac !important;
              color: #000;
            }

            .react-calendar__tile.available-date:hover {
              background-color: #4ade80 !important;
            }

            /* Unavailable dates - grey */
            .react-calendar__tile.unavailable-date {
              background-color: #e5e7eb !important;
              color: #9ca3af;
              cursor: not-allowed;
            }

            .react-calendar__tile.unavailable-date:hover {
              background-color: #e5e7eb !important;
            }

            /* Selected date - blue */
            .react-calendar__tile.selected-date {
              background-color: #3b82f6 !important;
              color: white !important;
            }

            .react-calendar__tile.selected-date:hover {
              background-color: #2563eb !important;
            }

            .react-calendar__tile--now {
              background-color: #dbeafe !important;
            }

            .react-calendar__tile--now.available-date {
              background-color: #86efac !important;
            }
          `}</style>
        </div>

        {/* Legend */}
        <div className="mb-6 bg-gray-50 p-4 rounded-lg">
          <h3 className="text-sm font-semibold text-gray-700 mb-3">Legend</h3>
          <div className="flex items-center gap-6">
            <div className="flex items-center gap-2">
              <div className="w-6 h-6 bg-green-300 rounded"></div>
              <span className="text-sm text-gray-700">Slots Available</span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-6 h-6 bg-gray-300 rounded"></div>
              <span className="text-sm text-gray-700">No Slots Available</span>
            </div>
            <div className="flex items-center gap-2">
              <div className="w-6 h-6 bg-blue-500 rounded"></div>
              <span className="text-sm text-gray-700">Selected Date</span>
            </div>
          </div>
        </div>
        {selectedDate && (
          <div className="mb-6">
            <h3 className="text-lg font-semibold text-gray-800 mb-3">
              Available Time Slots - {selectedDate.toLocaleDateString('en-US', { 
                month: 'long', 
                day: 'numeric', 
                year: 'numeric' 
              })}
            </h3>
            
            {timeSlotsForSelectedDate.length > 0 ? (
              <div className="grid grid-cols-2 gap-3">
                {timeSlotsForSelectedDate.map((slot) => (
                  <button
                    key={slot.timestamp}
                    onClick={() => handleTimeSlotClick(slot.timestamp)}
                    className={`p-4 rounded-lg border-2 transition ${
                      selectedTimeSlot === slot.timestamp
                        ? 'border-blue-500 bg-blue-50'
                        : 'border-gray-300 bg-white hover:border-blue-300'
                    }`}
                  >
                    <div className="text-center">
                      <div className="font-semibold text-gray-800">
                        {formatTime(slot.timestamp)}
                      </div>
                      <div className="text-xs text-gray-600 mt-1">
                        {slot.availableSlots} {slot.availableSlots === 1 ? 'slot' : 'slots'} left
                      </div>
                    </div>
                  </button>
                ))}
              </div>
            ) : (
              <div className="text-center text-gray-500 py-4">
                No time slots available for this date
              </div>
            )}
          </div>
        )}
        {selectedTimeSlot && (
          <button
            onClick={handleConfirmBooking}
            disabled={confirmAppointmentMutation.isPending}
            className="w-full bg-blue-500 hover:bg-blue-600 text-white font-semibold py-4 rounded-lg transition disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {confirmAppointmentMutation.isPending ? 'Confirming...' : 'Confirm Booking'}
          </button>
          
        )}
          
        {getOpenSlotsMutation.isPending && (
          <div className="text-center text-gray-600 py-4">
            Loading available slots...
          </div>
        )}
      </div>
    </div>
  );
};

export default MakeAppointment;