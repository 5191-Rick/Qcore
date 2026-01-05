import { useNavigate } from 'react-router-dom';
import { QRCodeSVG } from 'qrcode.react';
import { useMemo } from 'react';
import useTOTPWithSecret from '../hooks/useTOTPwithSecret';
import { getKioskGuid } from '../utils/kioskStorage';

interface EKioskQRGeneratorProps {
  kioskName?: string;
  baseUrl?: string;
}

function EKioskQRGenerator({ 
  kioskName = "E-Kiosk",
  baseUrl = window.location.origin 
}: EKioskQRGeneratorProps) {
  const navigate = useNavigate();
  const { totp, hasSecret, isGenerating, error } = useTOTPWithSecret();

  // Redirect if secret missing
  if (error && !hasSecret) {
    navigate('/eKioskTablet');
  }

  // Generate QR URL once per TOTP change
  const qrUrl = useMemo(() => {
    if (!totp) return '';

    const guid = getKioskGuid();
    if (!guid) {
      console.error('Kiosk GUID not found in localStorage');
      return '';
    }

    const url = new URL(`${baseUrl}/register`);
    url.searchParams.append('guid', guid);
    url.searchParams.append('totp', totp);

    return url.toString();
  }, [baseUrl, totp]);



  // Loading state (no longer blocked by QR regeneration)
  if (isGenerating) {
    return (  
      <div className="flex flex-col items-center justify-center min-h-screen bg-gradient-to-br from-purple-600 to-indigo-700">
        <div className="animate-spin rounded-full h-20 w-20 border-b-4 border-white mb-6"></div>
        <p className="text-2xl text-white font-semibold">Generating QR Code...</p>
      </div>
    );
  }

  // Error state
  if (error) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gradient-to-br from-purple-600 to-indigo-700 p-6">
        <div className="bg-white rounded-3xl shadow-2xl p-8 max-w-md text-center">
          <div className="text-6xl mb-4">Error</div>
          <h2 className="text-2xl font-bold text-gray-800 mb-4">Cannot Generate QR Code</h2>
          <p className="text-gray-600 mb-6">{error}</p>
          <p className="text-sm text-gray-500 mb-6">
            Please check your connection and try signing in again.
          </p>
          <button
            onClick={() => navigate('/kiosk/signin')}
            className="px-6 py-3 bg-red-600 text-white rounded-xl font-semibold hover:bg-purple-700 transition-colors"
          >
            Back to Sign In
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="flex flex-col items-center min-h-screen bg-gradient-to-br from-red-600 to-indigo-700 p-8 text-white">
      {/* Header */}
      <div className="text-center mb-8">
        <h1 className="text-5xl font-bold mb-3 drop-shadow-lg">
          {kioskName}
        </h1>
        <h2 className="text-3xl font-light opacity-95">
          Queue Registration
        </h2>
      </div>

      {/* QR Code */}
      <div className="bg-white rounded-3xl shadow-2xl p-10 mb-8">
        {qrUrl ? (
          <QRCodeSVG
            value={qrUrl}
            size={350}
            level="H"
            includeMargin={true}
            bgColor="#ffffff"
            fgColor="#000000"
          />
        ) : (
          <div className="w-[350px] h-[350px] flex items-center justify-center">
            <p className="text-gray-500">QR Code unavailable</p>
          </div>
        )}
        
           {/* <div className="fixed bottom-4 left-4 bg-black/80 backdrop-blur text-white p-4 rounded-lg text-xs font-mono max-w-md">
          <p className="mb-1"><strong>TOTP:</strong> {totp}</p>
          <p className="mb-1"><strong>EKiosk-Code:</strong> {getKioskGuid()}</p>
        <p className="break-all whitespace-pre-wrap">
          <strong>QR URL:</strong> {qrUrl}
        </p>
        </div> */}
      </div>




     
    </div>
  );
}

export default EKioskQRGenerator;
