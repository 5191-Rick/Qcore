import React, { useState, useEffect } from 'react';
import { fetchServicesTypeApi } from '../api/queueApi';
import { GreeterCreateQueueApi } from '../api/greeterApi';
import UserMenu from '../pages/servicepoints/components/UserMenu';
import { useUserContext } from '../pages/hooks/useUserContext';

const BACKGROUND_IMAGE_PATH = '/images/BackGround.png';

interface ServiceOption {
  guid: string;
  name: string;
  queuePrefix?: string;
  queueStartRange?: string;
  queueEndRange?: string;
}

const GreeterTakeQ: React.FC = () => {  
  const [services, setServices] = useState<ServiceOption[]>([]);
  const [selectedServiceGuid, setSelectedServiceGuid] = useState('');
  const [remarks, setRemarks] = useState('');
  const [loadingServices, setLoadingServices] = useState(true);
  const [isCreatingQueue, setIsCreatingQueue] = useState(false);
  const { username } = useUserContext();

  // Fetch services on component mount
  useEffect(() => {
    const fetchServices = async () => {
      try {
        setLoadingServices(true);
        const servicesData = await fetchServicesTypeApi();
        setServices(servicesData);
      } catch (error) {
        console.error('Error fetching services:', error);
        alert('Failed to load services. Please try again.');
      } finally {
        setLoadingServices(false);
      }
    };

    fetchServices();
  }, []);

  // Handle queue creation
  const handleCreateQueue = async () => {
    if (!selectedServiceGuid) {
      alert('Please select a service');
      return;
    }

    setIsCreatingQueue(true);

    try {
      const requestBody = {
        serviceGuid: selectedServiceGuid,
        remarks: remarks
      };

      const newQueue = await GreeterCreateQueueApi(requestBody);
      
      // Find the selected service name for display
      const selectedService = services.find(s => s.guid === selectedServiceGuid);
      
      alert(
        `Queue Created Successfully!\n\n` +
        `Queue Number: ${newQueue.queueNumber}\n` +
        `Service: ${selectedService?.name || 'N/A'}\n` +
        `Status: ${newQueue.statusName}\n` +
        `Position: ${newQueue.currentPosition}\n` +
        `Created: ${new Date(newQueue.createTime).toLocaleString()}`
      );

      // Reset form after successful creation
      setSelectedServiceGuid('');
      setRemarks('');
    } catch (error) {
      console.error('Error creating queue:', error);
      alert('Failed to create queue. Please try again.');
    } finally {
      setIsCreatingQueue(false);
    }
  };

  return (
     <div className="min-h-screen flex flex-col">
      {/* White Header Bar with UserMenu */}
      <div className="bg-white border-b border-gray-200 shadow-sm z-20">
        <div className="px-4 py-3 flex justify-end">
          <UserMenu username={username} />
        </div>
      </div>
    
    <div 
      className="min-h-screen flex items-center justify-center p-4"
      style={{
        backgroundImage: `url(${BACKGROUND_IMAGE_PATH})`,
        backgroundSize: 'cover',
        backgroundPosition: 'center',
        backgroundRepeat: 'no-repeat',
      }}
    >
  
      <div className="bg-white rounded-lg border border-gray-200 p-6 w-full max-w-md shadow-lg relative z-10">
        <h3 className="font-semibold text-2xl mb-6 text-gray-800">
          Take Queue Number
        </h3>
        
        <div className="space-y-4">
          {/* Service Dropdown */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Service
            </label>
            <select
              value={selectedServiceGuid}
              onChange={(e) => setSelectedServiceGuid(e.target.value)}
              className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-pointer"
              disabled={loadingServices}
            >
              <option value="" className="cursor-pointer">
                {loadingServices ? 'Loading services...' : '-- Select Service --'}
              </option>
              {services.map((service) => (
                <option key={service.guid} value={service.guid} className="cursor-pointer">
                  {service.name}
                </option>
              ))}
            </select>
          </div>

          {/* Remarks Textarea */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Remarks
            </label>
            <textarea 
              className="w-full border border-gray-300 rounded-md px-3 py-2 resize-none focus:outline-none focus:ring-2 focus:ring-blue-500" 
              rows={3}
              value={remarks}
              onChange={(e) => setRemarks(e.target.value)}
              placeholder="Enter remarks here... (optional)"
            />
          </div>

          {/* Submit Button */}
          <div>
            <button
              onClick={handleCreateQueue}
              disabled={isCreatingQueue || loadingServices || !selectedServiceGuid}
              className="w-full bg-blue-600 hover:bg-blue-700 disabled:bg-gray-400 disabled:cursor-not-allowed text-white font-medium py-3 px-4 rounded-md transition-colors cursor-pointer"
            >
              {isCreatingQueue ? 'Creating Queue...' : 'Submit'}
            </button>
          </div>
        </div>
      </div>
    </div>
    </div>
  );
};

export default GreeterTakeQ;