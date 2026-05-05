import React from "react";
import { useNavigate } from "react-router-dom";

const KioskHome: React.FC = () => {
  const navigate = useNavigate();

  return (
    <div className="flex flex-col items-center justify-center min-h-screen bg-gray-100">
      <h1 className="text-2xl font-bold mb-8 text-gray-800">
        Please select an option below
      </h1>

      <div className="flex gap-8"> 
        <button
          onClick={() => navigate("/kioskHome/WalkInService")}  
          className="bg-blue-500 hover:bg-blue-600 text-white font-semibold py-8 px-16 rounded-xl shadow-lg text-xl"
        >
          Walk-in Service
        </button>

        <button 
          onClick={() => navigate("/kioskHome/CheckQueueStatus")}
          className="bg-blue-500 hover:bg-blue-600 text-white font-semibold py-8 px-16 rounded-xl shadow-lg text-xl"
        >
          Check Queue Status
        </button>
      </div>
    </div>
  );
}; 

export default KioskHome;
