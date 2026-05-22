import React, { useState, useRef, useEffect } from 'react';
import { useMutation } from '@tanstack/react-query';
import { requestOtpApi, verifyOtpApi, resendOtpApi } from '../../../api/registerAppointment';
import { RequestOtpResponse } from '../../../types/RegisterAppointment';
import { useNavigate } from 'react-router-dom';
import AppLogo from '../../../components/AppLogo';

type VerificationMethod = 'phone' | 'email';


const AppointmentLandingPage: React.FC = () => {
  const [verificationMethod, setVerificationMethod] = useState<VerificationMethod>('phone');
  const [contact, setContact] = useState('');
  const [showOtpModal, setShowOtpModal] = useState(false);
  const [otpData, setOtpData] = useState<RequestOtpResponse | null>(null);
  const [error, setError] = useState('');
  const inputRefs = useRef<(HTMLInputElement | null)[]>([]);
  const navigate = useNavigate();

  //Auth state 
  const [_jwtToken, setJwtToken] = useState<string>('');
  const [otp, setOtp] = useState(['', '', '', '', '', '']);

  // Request OTP mutation
  const requestOtpMutation = useMutation({
    mutationFn: (contact: string) => requestOtpApi(contact),
    onSuccess: (response: RequestOtpResponse) => {
      setOtpData(response);
      setShowOtpModal(true);
      setError('');
      setOtp(['', '', '', '', '', '']);
    },
    onError: (err: any) => {
      setError(err?.response?.data?.message || 'Failed to send OTP. Please ensure you have the correct number and try again.');
    }
  });

  // Verify OTP mutation
  const verifyOtpMutation = useMutation({
    mutationFn: ({ otpGuid, otp }: { otpGuid: string; otp: string }) =>
      verifyOtpApi(otpGuid, otp),
    onSuccess: (token: string) => {
      setError('');

      if (token) {
        setJwtToken(token);
        localStorage.setItem('RegisterAppointmentToken', token);
        navigate('/Appointment/Dashboard');
      }

    },
    onError: (err: any) => {
      setError(err?.response?.data?.message || 'Invalid OTP. Please try again.');
      if (otpData) {
        const newTries = otpData.tries + 1;

        if (newTries >= otpData.maxTries) {
          setError('Your contact has been blocked due to too many failed attempts. Please try again later.');
          setTimeout(() => {
            handleGoBack();
          }, 3000);
        }

        setOtpData({
          ...otpData,
          tries: newTries
        });
      }
    }
  });

  // Resend OTP mutation
  const resendOtpMutation = useMutation({
    mutationFn: (otpGuid: string) => resendOtpApi(otpGuid),
    onSuccess: (response: RequestOtpResponse) => {
      setOtpData(response);
      setOtp(['', '', '', '', '', '']);
      setError('');
      inputRefs.current[0]?.focus();
    },
    onError: (err: any) => {
      setError(err?.response?.data?.message || 'Failed to resend OTP. Please try again.');
    }
  });

  const handleSendOtp = () => {
    if (!contact.trim()) {
      setError('Please enter your contact information');
      return;
    }

    setError('');
    requestOtpMutation.mutate(contact);
  };

  const handleOtpChange = (index: number, value: string) => {
    if (value.length > 1) {
      const pastedData = value.replace(/\D/g, '').slice(0, 6);
      const newOtp = [...otp];
      pastedData.split('').forEach((char, i) => {
        newOtp[i] = char;
      });
      setOtp(newOtp);
      const lastIndex = Math.min(pastedData.length, 5);
      inputRefs.current[lastIndex]?.focus();
      return;
    }

    if (!/^\d*$/.test(value)) return;
    const newOtp = [...otp];
    newOtp[index] = value;
    setOtp(newOtp);
    if (value && index < 5) {
      inputRefs.current[index + 1]?.focus();
    }
  };

  const handleKeyDown = (index: number, e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Backspace' && !otp[index] && index > 0) {
      inputRefs.current[index - 1]?.focus();
    }
  };

  const handleVerifyOtp = () => {
    const otpString = otp.join('');
    if (otpString.length !== 6) {
      setError('Please enter all 6 digits');
      return;
    }

    if (!otpData?.guid) {
      setError('Invalid session. Please request OTP again.');
      return;
    }

    if (otpData.tries >= otpData.maxTries) {
      setError('Your contact has been blocked due to too many failed attempts. Please try again later.');
      return;
    }

    setError('');

    verifyOtpMutation.mutate({
      otpGuid: otpData.guid,
      otp: otpString
    });
  };


  const handleResendOtp = () => {
    if (!otpData?.guid) {
      setError('Invalid session. Please request OTP again.');
      return;
    }

    setError('');
    resendOtpMutation.mutate(otpData.guid);
  };

  const handleGoBack = () => {
    setShowOtpModal(false);
    setOtp(['', '', '', '', '', '']);
    setOtpData(null);
    setError('');
  };

  useEffect(() => {
    if (showOtpModal) {
      inputRefs.current[0]?.focus();
    }
  }, [showOtpModal]);

  const isLoading = requestOtpMutation.isPending || verifyOtpMutation.isPending || resendOtpMutation.isPending;
  const remainingAttempts = otpData ? Math.max(0, otpData.maxTries - otpData.tries) : 0;

  return (
    <div className="bg-white flex items-center justify-center">
      {!showOtpModal ? (
        <div className="flex-1 flex flex-col items-center justify-center mb-3 mt-1">
          {/* top panel logo & logout */}
          <div className="flex items-center justify-between px-3 py-1">
            {/* Left spacing */}
            <div className="w-[50px] sm:w-[140px]"></div>
            {/* Center Logo */}
            <div className="flex justify-center flex-1">
              <AppLogo />
            </div>
            {/* Right spacing */}
            <div className="w-[50px] sm:w-[140px] flex justify-end mt-4 sm:mt-7 mr-0">

            </div>
          </div>
          <div className="w-full max-w-2xl bg-white rounded-lg shadow-md border border-gray-200 p-6">
            <h1 className="text-3xl font-bold text-gray-800 text-center mb-8">
              Select a method for verification
            </h1>

            <div className="space-y-6">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Verification Method
                </label>
                <select
                  value={verificationMethod}
                  onChange={(e) => {
                    setVerificationMethod(e.target.value as VerificationMethod);
                    setContact('');
                    setError('');
                  }}
                  className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent outline-none transition text-base"
                >
                  <option value="phone">Phone Number</option>
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  {verificationMethod === 'phone' ? 'Phone Number' : 'Email Address'}
                </label>
                <input
                  type={verificationMethod === 'phone' ? 'tel' : 'email'}
                  value={contact}
                  onChange={(e) => {
                    setContact(e.target.value);
                    setError('');
                  }}
                  placeholder={verificationMethod === 'phone' ? 'Enter phone number' : 'Enter email address'}
                  className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent outline-none transition text-base"
                />
              </div>

              {error && (
                <div className="text-red-500 text-sm text-center">
                  {error}
                </div>
              )}

              <button
                onClick={handleSendOtp}
                disabled={isLoading}
                className="w-full stn-bluebg-btn hover:bg-blue-600 text-white font-semibold py-3 rounded-lg transition disabled:opacity-50 disabled:cursor-not-allowed text-base"
              >
                {requestOtpMutation.isPending ? 'Sending...' : 'Send OTP'}
              </button>
            </div>
          </div>
        </div>

      ) : (
        otpData && (
          <div className="w-full h-screen flex flex-col bg-white mb-3 mt-1">
            <div className="flex-1 flex flex-col items-center justify-center">
              {/* top panel logo & logout */}
              <div className="flex items-center justify-between px-3 py-1">
                {/* Left spacing */}
                <div className="w-[50px] sm:w-[140px]"></div>
                {/* Center Logo */}
                <div className="flex justify-center flex-1">
                  <AppLogo />
                </div>
                {/* Right spacing */}
                <div className="w-[50px] sm:w-[140px] flex justify-end mt-4 sm:mt-7 mr-0">

                </div>
              </div>
              <div className="w-full max-w-2xl bg-white rounded-lg shadow-md border border-gray-200 p-6">
                <button
                  onClick={handleGoBack}
                  className="flex items-center text-gray-600 hover:text-gray-800 mb-5"
                >
                  <svg className="w-6 h-6 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
                  </svg>
                  <span className="text-base font-medium">Back</span>
                </button>
                <div className="flex justify-center mb-8">
                  <div className="w-24 h-24 rounded-full bg-blue-100 flex items-center justify-center">
                    <div className="w-20 h-20 rounded-full border-4 border-blue-500 flex items-center justify-center">
                      <span className="text-blue-500 font-bold text-lg">OTP</span>
                    </div>
                  </div>
                </div>

                <h2 className="text-3xl font-bold text-gray-800 text-center mb-3">
                  Verify OTP
                </h2>
                <p className="text-gray-600 text-center mb-8 text-base">
                  Enter the 6-digit code sent to{' '}
                  <span className="font-semibold">{contact}</span>
                </p>

                <div className="flex flex-col items-center gap-4 mb-6">
                  <div className="flex items-center flex-nowrap gap-1 sm:gap-2 px-1 py-1 rounded-lg overflow-x-auto">
                    <span className="text-lg sm:text-2xl font-bold text-gray-700 whitespace-nowrap">
                      {otpData.prefix}- {otp.map((digit, index) => (
                        <input
                          key={index}
                          ref={(el) => { inputRefs.current[index] = el; }}
                          type="text"
                          inputMode="numeric"
                          value={digit}
                          onChange={(e) => handleOtpChange(index, e.target.value)}
                          onKeyDown={(e) => handleKeyDown(index, e)}
                          disabled={remainingAttempts === 0}
                          className="w-10 h-12 sm:w-12 sm:h-14 text-center text-lg sm:text-xl font-semibold border-2 border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none transition disabled:bg-gray-100 disabled:cursor-not-allowed"
                        />
                      ))}</span>
                  </div>
                </div>

                <div className="text-center mb-4">
                  <p className="text-base text-gray-600">
                    Attempts remaining:{' '}
                    <span className={`font-semibold ${remainingAttempts === 0 ? 'text-red-600' : 'text-gray-800'}`}>
                      {remainingAttempts}
                    </span>
                  </p>
                </div>

                {error && (
                  <div className="text-red-500 text-sm text-center mb-4">
                    {error}
                  </div>
                )}

                <div className="text-center mb-6">
                  <span className="text-gray-600 text-base">Didn't receive code? </span>
                  <button
                    onClick={handleResendOtp}
                    disabled={isLoading || remainingAttempts === 0}
                    className="stn-blue-txt font-semibold text-base hover:underline disabled:opacity-50"
                  >
                    Resend OTP
                  </button>
                </div>

                <button
                  onClick={handleVerifyOtp}
                  disabled={isLoading || remainingAttempts === 0}
                  className="w-full stn-bluebg-btn hover:bg-blue-600 text-white font-semibold py-4 rounded-lg transition disabled:opacity-50 disabled:cursor-not-allowed text-base"
                >
                  {verifyOtpMutation.isPending ? 'Verifying...' : 'Verify OTP'}
                </button>
              </div>
            </div>
          </div>
        )
      )}
    </div>
  );
};

export default AppointmentLandingPage;