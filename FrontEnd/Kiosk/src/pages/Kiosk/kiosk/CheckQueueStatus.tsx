import React, { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { KioskGetQueuePosition } from "../../../types/Queue";
import { fetchQueuePosition } from "../../../api/kioskApi";
import { useNavigate } from "react-router-dom";
import { useKioskTimer } from "../../../utils/useKioskTimer";

const CheckQueueStatus: React.FC = () => {
  const [queueNumber, setQueueNumber] = useState<string>("");
  const [submittedQueue, setSubmittedQueue] = useState<string>("");
  const navigate = useNavigate();

  useKioskTimer(30000);
  
  const {
    data,
    error,
    isLoading,
    isFetching,
  } = useQuery<KioskGetQueuePosition>({
    queryKey: ["queuePosition", submittedQueue],
    queryFn: () => fetchQueuePosition(submittedQueue),
    enabled: !!submittedQueue,
    retry: false,
  });

  const handleSearch = () => {
    if (!queueNumber.trim()) return;
    setSubmittedQueue(queueNumber.trim());
  };

  // Function to render the appropriate message based on status
  const renderQueueMessage = () => {
    if (!data) return null;

    const { currentPosition, status } = data;

    if (status === "Waiting") {
      if (currentPosition === 1) {
        return (
          <div className="text-lg mt-2 text-green-600 font-semibold">
           <p className="mt-2">
              Next one is you :D
            </p>
          </div>
        );
      } else {
        return (
          <div className="text-lg mt-2">
            <p className="mt-2">
              There are <strong>{currentPosition - 1}</strong> people in front of you.
            </p>
          </div>
        );
      }
    } else if (status === "missed") {
      return (
        <div className="text-lg mt-2 text-blue-600 font-semibold">
          <p className="text-xl mt-2">Your queue has been completed</p>
        </div>
      );
    } else if (status === "Ended") {
      return (
        <div className="text-lg mt-2 text-orange-600 font-semibold">
          <p className="text-xl mt-2">Your queue has been completed</p>
        </div>
      );
    } else if (status === "stored") {
      return (
        <div className="text-lg mt-2 text-red-600 font-semibold">
          <p className="text-xl mt-2">Your queue has been cancelled</p>
        </div>
      );
    
    } else {
      // For any other status
      return (
        <div className="text-lg mt-2 text-gray-600">
          <p className="mt-2">Status: <strong>{status}</strong></p>
        </div>
      );
    }
  };

  return (
    <div className="flex flex-col items-center justify-center p-6">
      <h2 className="text-2xl font-bold mb-4">Check Your Queue Status</h2>

      {/* Input */}
      <div className="flex gap-2 mb-4">
        <input
          type="text"
          placeholder="Enter Your Queue Number"
          value={queueNumber}
          onChange={(e) => setQueueNumber(e.target.value)}
          className="border rounded-lg p-2"
        />
        <button
          onClick={handleSearch}
          className="bg-blue-500 text-white px-4 py-2 rounded-lg hover:bg-blue-600"
        >
          Search
        </button>
      </div>

      {/* Results */}
      {isLoading || isFetching ? (
        <p>Loading queue status...</p>
      ) : error ? (
        <p className="text-red-500">
          There is no such queue in the list. Please check if you have the
          correct Queue Number
        </p>
      ) : data ? (
        renderQueueMessage()
      ) : (
        submittedQueue && <p>No queue info found.</p>
      )}

      <button
        onClick={() => navigate("/KioskHome")}
        className="mt-6 bg-blue-500 text-white px-4 py-2 rounded-lg hover:bg-blue-600"
      >
        Back to Home
      </button>
    </div>
  );
};

export default CheckQueueStatus;