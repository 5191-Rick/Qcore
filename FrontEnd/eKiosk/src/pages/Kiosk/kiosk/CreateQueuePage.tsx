import React from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { KioskCreate } from "../../../types/Queue";
import { toast } from "react-toastify";
import { useKioskTimer } from "../../../utils/useKioskTimer";

const CreateQueuePage: React.FC = () => {
  const location = useLocation();
  const navigate = useNavigate();
  
  useKioskTimer(10000);
  // Get the queue data that was passed from WalkInService
  const queueData = location.state?.queue as KioskCreate;
  const service = location.state?.service;

  // If no queue data was passed, redirect back to services
  React.useEffect(() => {
    if (!queueData) {
      navigate("/kiosk/walk-in-service");
      toast("Error when creating Queue. Please wait for further asisstant.")
    }
  }, [queueData, navigate]);

  const handleBackToHome = () => {
    navigate("/kioskHome");
  };

 

  if (!queueData) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-100">
        <div className="text-center text-lg text-gray-600">
          Loading queue information...
        </div>
      </div>
    );
  }

  return (
    <div className="flex flex-col items-center justify-center min-h-screen bg-gray-100 p-6">
      {/* Main Queue Display Card */}
      <div className="bg-white shadow-xl rounded-2xl p-8 text-center max-w-md w-full mb-6">
        {/* Queue Number - Large Display */}
        <div className="mb-6">
          <h2 className="text-sm font-medium text-gray-500 uppercase tracking-wide mb-2">
            Your Queue Number
          </h2>
          <h1 className="text-6xl font-bold text-black-600 mb-4">
            {queueData.queueNumber} 
          </h1>
        </div>

        {/* Service Type */}
        <div className="mb-4">
          <h3 className="text-lg font-semibold text-gray-800 mb-1">
            {queueData.service?.name || service?.name || 'Service'}
          </h3>
        </div>

        {/* Registration Time */}
        <div className="mb-6">
          <p className="text-sm text-gray-500 mb-1">Registered at:</p>
          <p className="text-base font-medium text-gray-700">
            {new Date(queueData.createTime).toLocaleString()}
          </p>
        </div>
      
      </div>

      {/* Action Buttons */}
      <div className="flex gap-4 w-full max-w-md">
        <button
          onClick={handleBackToHome}
          className="flex-1 bg-gray-500 hover:bg-gray-600 text-white py-3 px-6 rounded-lg font-medium transition-colors"
        >
          Back to Home
        </button>
      
      </div>

      {/* Additional Info */}
      <div className="mt-6 text-center text-sm text-gray-500">
        <p>Please wait for your number to be called</p>
      </div>
    </div>
  );
};

export default CreateQueuePage;