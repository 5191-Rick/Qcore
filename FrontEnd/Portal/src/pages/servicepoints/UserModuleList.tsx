import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { fetchServicePointModulesApi } from '../../api/queueApi';
import { fetchUserModuleListApi } from '../../api/moduleApi.ts';
import UserMenu from './components/UserMenu';
import { useUserContext } from '../hooks/useUserContext';
import { UserModule } from '../../types/Module';


const BACKGROUND_IMAGE_PATH = '/images/module.png';

interface ServicePoint {
  guid: string;
  name: string;
}
const MODULE_IDS = {
  SERVICE_POINT: 2,
  CONFIGURATION: 3,
  GREETER: 4,
  REPORT: 5,
} as const;

const UserModuleListPage: React.FC = () => {
  const [userModules, setUserModules] = useState<UserModule[]>([]);
  const [servicePoints, setServicePoints] = useState<ServicePoint[]>([]);
  const [selectedModuleId, setSelectedModuleId] = useState<number | ''>('');
  const [selectedServicePointGuid, setSelectedServicePointGuid] = useState('');
  const [loadingModules, setLoadingModules] = useState(true);
  const [loadingServicePoints, setLoadingServicePoints] = useState(false);
  const { username } = useUserContext();
  const navigate = useNavigate();

  // Prevent back navigation
  useEffect(() => {
    window.history.pushState(null, '', window.location.href);
    window.onpopstate = () => {
      window.history.go(1);
    };

    return () => {
      window.onpopstate = null;
    };
  }, []);

  // Fetch user modules on mount
  useEffect(() => {
    const fetchModules = async () => {
      try {
        setLoadingModules(true);
        const modulesData = await fetchUserModuleListApi();
        setUserModules(modulesData);
      } catch (err) {
        console.error('Error fetching user modules:', err);
        alert('Failed to load modules. Please try again.');
      } finally {
        setLoadingModules(false);
      }
    };

    fetchModules();
  }, []);

  // Fetch service points when Service Point module is selected
  useEffect(() => {
    const fetchServicePoints = async () => {
      if (selectedModuleId === MODULE_IDS.SERVICE_POINT) {
        try {
          setLoadingServicePoints(true);
          const servicePointsData = await fetchServicePointModulesApi();
          setServicePoints(servicePointsData);
        } catch (err) {
          console.error('Error fetching service points:', err);
          alert('Failed to load service points. Please try again.');
        } finally {
          setLoadingServicePoints(false);
        }
      } else {
        // Clear service points if another module is selected
        setServicePoints([]);
        setSelectedServicePointGuid('');
      }
    };

    fetchServicePoints();
  }, [selectedModuleId]);

  // Handle module selection change
  const handleModuleChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const value = e.target.value;
    setSelectedModuleId(value === '' ? '' : Number(value));
  };

  // Handle form submission and navigation
  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!selectedModuleId) {
      alert('Please select a module.');
      return;
    }

    // Service Point requires a service point selection
    if (selectedModuleId === MODULE_IDS.SERVICE_POINT) {
      if (!selectedServicePointGuid) {
        alert('Please select a service point.');
        return;
      }
      localStorage.setItem('selectedModuleGuid', selectedServicePointGuid);
      navigate('/servicepoint');
      return;
    }

    // Navigate based on selected module
    switch (selectedModuleId) {
      case MODULE_IDS.CONFIGURATION:
        navigate('/configuration');
        break;
      case MODULE_IDS.GREETER:
        navigate('/greeter');
        break;
      case MODULE_IDS.REPORT:
        navigate('/report');
        break;
      default:
        alert('Invalid module selection.');
    }
  };

  // Check if Service Point module is selected
  const isServicePointSelected = selectedModuleId === MODULE_IDS.SERVICE_POINT;

  return (
    <div className="min-h-screen flex flex-col">
      {/* White Header Bar with UserMenu */}
      <div className="bg-white border-b border-gray-200 shadow-sm z-20">
        <div className="px-4 py-3 flex justify-end">
          <UserMenu username={username} />
        </div>
      </div>

      {/* Main Content Area with Background */}
      <div 
        className="flex-1 flex flex-col items-center justify-center relative"
        style={{
          backgroundImage: `url(${BACKGROUND_IMAGE_PATH})`,
          backgroundSize: 'cover',
          backgroundPosition: 'center',
          backgroundRepeat: 'no-repeat',
        }}
      >
      
        

        {/* Module Selection Form */}
        <form
          onSubmit={handleSubmit}
          className="bg-white p-8 rounded-lg shadow-xl w-full max-w-md relative z-10"
        >
          <h2 className="text-2xl font-semibold mb-6 text-gray-800">Select a Module</h2>
          
          {/* User Module Dropdown */}
          <div className="mb-4">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Module
            </label>
            <select
              value={selectedModuleId}
              onChange={handleModuleChange}
              className="w-full border border-gray-300 rounded-lg p-3 focus:outline-none focus:ring-2 cursor-pointer focus:ring-blue-500"
              disabled={loadingModules}
            >
              <option value="">-- Select Module --</option>
              {userModules.map((module) => (
                <option key={module.id} value={module.id}>
                  {module.name}
                </option>
              ))}
            </select>
            {loadingModules && (
              <p className="text-sm text-gray-500 mt-1">Loading modules...</p>
            )}
          </div>

          {/* Service Point Dropdown - Only shown when Service Point is selected */}
          {isServicePointSelected && (
            <div className="mb-4 animate-fadeIn">
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Service Point
              </label>
              <select
                value={selectedServicePointGuid}
                onChange={(e) => setSelectedServicePointGuid(e.target.value)}
                className="w-full border border-gray-300 rounded-lg p-3 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-pointer"
                disabled={loadingServicePoints}
              >
                <option value="">-- Select Service Point --</option>
                {servicePoints.map((sp) => (
                  <option key={sp.guid} value={sp.guid}>
                    {sp.name}
                  </option>
                ))}
              </select>
              {loadingServicePoints && (
                <p className="text-sm text-gray-500 mt-1">Loading service points...</p>
              )}
            </div>
          )}

          {/* Submit Button */}
          <button
            type="submit"
            className="w-full bg-blue-600 text-white py-3 rounded-lg hover:bg-blue-700 transition-colors duration-200 font-medium disabled:bg-gray-400 disabled:cursor-not-allowed cursor-pointer"
            disabled={loadingModules || (isServicePointSelected && loadingServicePoints)}
          >
            {loadingModules ? 'Loading...' : 'Submit'}
          </button>

          {/* Show selected module description */}
          {selectedModuleId && (
            <div className="mt-4 p-3 bg-blue-50 rounded-lg">
              <p className="text-sm text-gray-700">
                {userModules.find(m => m.id === selectedModuleId)?.description}
              </p>
            </div>
          )}
        </form>

        <style>{`
          @keyframes fadeIn {
            from {
              opacity: 0;
              transform: translateY(-10px);
            }
            to {
              opacity: 1;
              transform: translateY(0);
            }
          }
          .animate-fadeIn {
            animation: fadeIn 0.3s ease-in-out;
          }
        `}</style>
      </div>
    </div>
  );
};

export default UserModuleListPage;