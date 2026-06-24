import React, { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useMutation, useQuery } from '@tanstack/react-query';
import Calendar from 'react-calendar';
import 'react-calendar/dist/Calendar.css';
import { getAppointmentServiceListApi, getOpenAppointmentListApi, createEditReservationApi } from '../../api/registerAppointment';
import { OpenAppointmentListResponse } from '../../types/RegisterAppointment';
import { toast } from 'react-toastify';
//import TopPanelLayout from '../../components/layout/TopPanelLayout';
import AppointmentHeader from '../../components/layout/AppointmentHeader';

const MakeEditAppointment: React.FC = () => {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const jwtToken = localStorage.getItem('RegisterAppointmentToken') || '';

  const serviceGuid = searchParams.get('serviceGuid') || '';

  const [apptGuid, setApptGuid] = useState<string>('');
  const [selectedDate, setSelectedDate] = useState<Date | null>(null);
  const [selectedTimeSlot, setSelectedTimeSlot] = useState<string>('');
  const [openSlotsData, setOpenSlotsData] = useState<OpenAppointmentListResponse | null>(null);

  const { data: serviceList } = useQuery({
    queryKey: ['appointmentServiceList'],
    queryFn: () => getAppointmentServiceListApi(jwtToken),
    refetchOnWindowFocus: false
  });

  const selectedService = serviceList?.find(s => s.guid === serviceGuid);

  const createEditReservationMutation = useMutation({
    mutationFn: () => createEditReservationApi(jwtToken, apptGuid, serviceGuid, selectedTimeSlot),
    onSuccess: (response) => {
      navigate(`/Appointment/Confirm-Edit-Appointment?reservationGuid=${response.guid}`);
    },
    onError: (error: any) => {
      console.error('Failed to create reservation:', error);
      toast.error(error?.response?.data?.message || 'Failed to create reservation. Please try again.');
    },
  });

  const getOpenSlotsMutation = useMutation({
    mutationFn: (serviceGuid: string) => getOpenAppointmentListApi(jwtToken, serviceGuid),
    onSuccess: (data) => {
      setOpenSlotsData(data);
      setSelectedDate(null);
      setSelectedTimeSlot('');
    },
    onError: (error: any) => {
      console.error('Failed to fetch open slots:', error);
      toast.error('Failed to load available slots. Please try again.');
    },
  });

  useEffect(() => {
    if (serviceGuid) {
      getOpenSlotsMutation.mutate(serviceGuid);
    }
  }, [serviceGuid]);

  useEffect(() => {
    const guidFromUrl = searchParams.get('guid');

    if (guidFromUrl) {
      setApptGuid(guidFromUrl);
      sessionStorage.setItem('appointmentGuid', guidFromUrl);

      window.history.replaceState({}, '', '/Appointment/Edit-Make');
    } else {
      const guidFromSession = sessionStorage.getItem('appointmentGuid');
      if (guidFromSession) {
        setApptGuid(guidFromSession);
      }
    }
  }, [searchParams]);

  const hasAvailableSlots = (date: Date): boolean => {
    if (!openSlotsData) return false;

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const dateString = `${year}-${month}-${day}`;

    return openSlotsData.openTimeSlotDates.some(slot =>
      slot.date.split('T')[0] === dateString
    );
  };

  const getTimeSlotsForDate = (date: Date) => {
    if (!openSlotsData) return [];

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const dateString = `${year}-${month}-${day}`;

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
    if (value instanceof Date) {
      if (hasAvailableSlots(value)) {
        const normalizedDate = new Date(value.getFullYear(), value.getMonth(), value.getDate());
        setSelectedDate(normalizedDate);
        setSelectedTimeSlot('');
      }
    }
  };

  const handleTimeSlotClick = (timestamp: string) => {
    setSelectedTimeSlot(timestamp);
  };

  const handleNext = () => {
    if (!selectedDate || !selectedTimeSlot) {
      return;
    }
    createEditReservationMutation.mutate();
  };


  const handleBack = () => {
    navigate('/Appointment/Edit-Appointment');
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
    <div className="min-h-screen pt-1">
      <AppointmentHeader showLogout />
      {/* top panel logo & logout */}
      {/* <TopPanelLayout /> */}
      {/* Header */}
      <div className="pt-[80px]">
        <h1 className="text-2xl font-bold text-center text-gray-500">Edit an Appointment</h1>
        {selectedService && (
          <p className="text-center text-xl mt-2 text-gray-500">{selectedService.name}</p>
        )}
      </div>

      <div className="p-3 pb-48">
        <div className="mb-5">
          <button
            onClick={handleBack}
            className="stn-secondary-btn flex items-center gap-2"
          >
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
            </svg>
            <span>Back</span>
          </button>
        </div>
        <div className="mb-6">
          <div className="calendar-container">
            <Calendar
              onChange={handleDateClick}
              value={selectedDate}
              tileClassName={tileClassName}
              minDate={new Date()}
              className="w-full border-none shadow-lg rounded-lg"
              showDoubleView={false}
              prev2Label={null}
              next2Label={null}
              calendarType="gregory"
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
              
            .react-calendar__navigation__label {
              pointer-events: none;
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
              cursor: not-allowed !important;
            }

            .react-calendar__tile.unavailable-date:hover {
              background-color: #e5e7eb !important;
            }

            /* Selected date - blue */
            .react-calendar__tile.selected-date {
              background-color: #0034a2 !important;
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
              <div className="w-6 h-6 stn-bluebg-banner rounded"></div>
              <span className="text-sm text-gray-700">Selected Date</span>
            </div>
          </div>
        </div>

        {selectedDate && (
          <div className="mb-6">
            <h3 className="text-lg font-semibold text-gray-500 mb-3">
              Available Time Slots - {selectedDate.toLocaleDateString('en-US', {
                month: 'long',
                day: 'numeric',
                year: 'numeric'
              })}
            </h3>

            {timeSlotsForSelectedDate.length > 0 ? (
              <>
                <div className="grid grid-cols-2 gap-3">
                  {timeSlotsForSelectedDate.map((slot) => (
                    <button
                      key={slot.timestamp}
                      onClick={() => handleTimeSlotClick(slot.timestamp)}
                      className={`p-4 rounded-lg border-2 transition ${selectedTimeSlot === slot.timestamp
                          ? 'border-blue-500 bg-blue-50'
                          : 'border-gray-300 bg-white hover:border-blue-300'
                        }`}
                    >
                      <div className="text-center">
                        <div className="font-semibold text-gray-800">
                          {formatTime(slot.timestamp)}
                        </div>
                        <div className="text-mid text-gray-600 mt-1">
                          {slot.availableSlots} {slot.availableSlots === 1 ? 'slot' : 'slots'} left
                        </div>
                      </div>
                    </button>
                  ))}
                </div>
              </>
            ) : (
              <div className="text-center text-gray-500 py-4">
                No time slots available for this date
              </div>
            )}
          </div>
        )}

        <div className="flex justify-end mt-6">
          <button
            onClick={handleNext}
            disabled={!selectedDate || !selectedTimeSlot}
            className={`stn-primary-btn flex items-center gap-2 ${!selectedDate || !selectedTimeSlot
                ? 'opacity-50 cursor-not-allowed'
                : ''
              }`}
          >
            <span>Next</span>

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
                d="M9 5l7 7-7 7"
              />
            </svg>
          </button>
        </div>

        {getOpenSlotsMutation.isPending && (
          <div className="text-center text-gray-500 py-4 mt-4">
            Loading available slots...
          </div>
        )}
      </div>
    </div>
  );
};

export default MakeEditAppointment;