// src/components/CreateQueue.tsx
import React, { useEffect, useState } from 'react';
import { createQueueApi,fetchServicesTypeApi } from '../../../api/queueApi';
import { TypeofServices,CreateQueueD } from '../../../types/Queue';
import { toast } from 'react-toastify';


const CreateQueue: React.FC = () => {
  const [isOpen, setIsOpen] = useState(false);
  const [services, setServices] = useState<TypeofServices[]>([]);
  const [selectedService, setSelectedService] = useState('');
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<CreateQueueD | null>(null);
  const [error, setError] = useState<string | null>(null);

 
  useEffect(() => {
    if (!isOpen) return;

    const loadServices = async () => {
      try {
        const data = await fetchServicesTypeApi(); //get the service guid :Deposit 
        setServices(data);
      } catch (err) {
        console.error(err);
        setError('Failed to fetch services.');
      }
    };

    loadServices();
  }, [isOpen]);

  const handleCreateQueue = async () => {
    const moduleGuid = localStorage.getItem('selectedModuleGuid');


    if (!moduleGuid || !selectedService) {
      setError('Module or Service is not selected.');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const result = await createQueueApi(moduleGuid, selectedService);
      toast.success(`Queue number: ${result.queueNumber} is created`);
      closeModal(
        
      )
    } catch (err) {
      console.error(err);
      setError('Failed to create queue.');
    } finally {
      setLoading(false);
    }
  };

  const closeModal = () => {
    setIsOpen(false);
    setSelectedService('');
    setResult(null);
    setError(null);
  };

  return (
    <>
      <button
        onClick={() => setIsOpen(true)}
        className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-green-700"
      >
        Create Queue
      </button>

      {isOpen && (
        <div className="fixed inset-0 bg-black bg-opacity-40 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg shadow-lg p-6 w-full max-w-md">
            <h2 className="text-xl font-semibold mb-4">Create Queue</h2>

            {loading ? (
              <p>Creating queue...</p>
            ) : result ? (
              <div className="text-green-600">
                <p>Queue Created!</p>
                <p>Queue Number: {result.queueNumber}</p>
              </div>
            ) : (
              <>
                <label className="block mb-2 font-medium">Select Service</label>
                <select
                  className="w-full border p-2 rounded mb-4"
                  value={selectedService}
                  onChange={(e) => setSelectedService(e.target.value)}
                >
                  <option value="">-- Select --</option>
                  {services.map((s) => (
                    <option key={s.guid} value={s.guid}>
                      {s.name}
                    </option>
                  ))}
                </select>

                {error && <p className="text-red-500 mb-2">{error}</p>}

                <div className="flex gap-4">
                  <button
                    onClick={handleCreateQueue}
                    className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700"
                  >
                    Confirm
                  </button>
                  <button
                    onClick={closeModal}
                    className="text-gray-600 hover:underline"
                  >
                    Cancel
                  </button>
                </div>
              </>
            )}

            {result && (
              <button
                onClick={closeModal}
                className="mt-4 w-full text-center text-gray-600 hover:underline"
              >
                Close
              </button>
            )}
          </div>
        </div>
      )}
    </>
  );
};

export default CreateQueue;


