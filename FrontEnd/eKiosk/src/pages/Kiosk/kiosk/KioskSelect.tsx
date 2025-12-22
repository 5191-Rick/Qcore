// pages/Kiosk/KioskSelect.tsx
import React from "react";
import { useNavigate } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { fetchKioskListApi } from "../../../api/kioskApi";
import { KioskResponse } from "../../../types/Queue";



const KioskSelect: React.FC = () => {
  const navigate = useNavigate();

  const { data: kiosks, isLoading, isError, error } = useQuery<KioskResponse[]>({
    queryKey: ["kiosk-list"],
    queryFn: fetchKioskListApi,
  });

  const handleKioskSelect = (kioskGuid: string) => {
    localStorage.setItem('selectedKiosk', JSON.stringify({ 
      guid: kioskGuid       
    }));
    
    // Navigate to KioskHome
    navigate("/kioskHome");
  };

  if (isLoading) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-blue-500 mb-4"></div>
        <p className="text-xl text-gray-600">Loading kiosks...</p>
      </div>
    );
  }

  if (isError) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50 p-6">
        <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-red-800 mb-2">
            Unable to Load Kiosks
          </h2>
          <p className="text-red-600 mb-4">
            {error?.message || "Failed to load kiosks. Please try again."}
          </p>
          <button
            onClick={() => window.location.reload()}
            className="bg-red-500 hover:bg-red-600 text-white px-4 py-2 rounded-lg font-medium"
          >
            Retry
          </button>
        </div>
      </div>
    );
  }

  if (!kiosks || kiosks.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50 p-6">
        <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-yellow-800 mb-2">
            No Kiosks Available
          </h2>
          <p className="text-yellow-600 mb-4">
            There are currently no kiosks available for selection.
          </p>
          <button
            onClick={() => window.location.reload()}
            className="bg-blue-500 hover:bg-blue-600 text-white px-4 py-2 rounded-lg font-medium"
          >
            Refresh
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="flex flex-col items-center min-h-screen bg-gray-50 p-6">
      {/* Title */}
      <h1 className="text-3xl font-bold mb-4 text-gray-800 text-center">
        Kiosk Selection
      </h1>
      
      {/* Subtitle */}
      <p className="text-lg text-gray-600 mb-8 text-center">
        Please select an option below.
      </p>

      {/* Kiosk selection list */}
      <div className="flex flex-col gap-4 w-full max-w-2xl">
        {kiosks.map((kiosk) => (
          <button
            key={kiosk.guid}
            onClick={() => handleKioskSelect(kiosk.guid)}
            className="flex flex-col items-center justify-center p-7 bg-white shadow-lg rounded-xl text-xl font-semibold text-gray-700 border-2 border-gray-200 hover:border-blue-500 hover:shadow-xl transition-all duration-200 transform hover:scale-[1.02] w-full h-32"
          >
            <div className="flex items-center">
         
              <div className="flex flex-col items-center">
                <span className="text-xl">{kiosk.name}</span>
                <span className="text-sm text-gray-500 mt-1">
                
                </span>
              </div>
            </div>
          </button>
        ))}
      </div>
    </div>
  );
};

export default KioskSelect;