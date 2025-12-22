import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { loginApi } from '../api/CredentialApi';
import { motion } from 'framer-motion';

const BACKGROUND_IMAGE_PATH = '/images/module.png';

function LoginPage() {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [message, setMessage] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  const navigate = useNavigate();

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();

    if (isLoading) return; // prevent double submit

    setMessage('');
    setIsLoading(true);

    try {
      await loginApi(username, password);
      navigate('/ServicePointModule');
    } catch (error: any) {
      setMessage(
        error?.response?.data?.message ||
        error?.message ||
        'Login failed'
      );
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div
      className="min-h-screen flex items-center justify-center relative"
      style={{
        backgroundImage: `url(${BACKGROUND_IMAGE_PATH})`,
        backgroundSize: 'cover',
        backgroundPosition: 'center',
      }}
    >
      {/* Background dark overlay */}
      <div className="absolute inset-0 bg-black/40" />

      {/* Login Card */}
      <div className="relative z-10 w-full max-w-md bg-white rounded-lg shadow-lg p-8 mx-4">
        
        {/* Logo */}
        <div className="flex justify-center mb-6">
          <motion.img
            src="/images/singlife.png"
            layoutId="singlife-logo"
            layout="position"
            className="max-w-[250px]"
            transition={{
              type: 'tween',
              duration: 2,
              ease: 'easeInOut',
            }}
            alt="Logo"
          />
        </div>

        {/* Title */}
        <h3 className="text-2xl font-bold text-center mb-6">
          Queue Management System
        </h3>

        {/* Login Form */}
        <form onSubmit={handleLogin} className="space-y-4">
          <input
            type="text"
            placeholder="Username"
            value={username}
            disabled={isLoading}
            onChange={(e) => setUsername(e.target.value)}
            required
            className="w-full px-4 py-2 border border-gray-300 rounded-md
                       focus:outline-none focus:ring-2 focus:ring-blue-500
                       disabled:opacity-60 disabled:cursor-not-allowed"
          />

          <input
            type="password"
            placeholder="Password"
            value={password}
            disabled={isLoading}
            onChange={(e) => setPassword(e.target.value)}
            required
            className="w-full px-4 py-2 border border-gray-300 rounded-md
                       focus:outline-none focus:ring-2 focus:ring-blue-500
                       disabled:opacity-60 disabled:cursor-not-allowed"
          />

          <button
            type="submit"
            disabled={isLoading}
            className={`w-full py-2 rounded-md text-white transition flex items-center justify-center gap-2
              ${isLoading
                ? 'bg-blue-400 cursor-not-allowed'
                : 'bg-blue-600 hover:bg-blue-700 cursor-pointer'
              }`}
          >
            {isLoading && (
              <span className="h-4 w-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
            )}
            {isLoading ? 'Logging in…' : 'Login'}
          </button>
        </form>

        {/* Error Message */}
        {message && (
          <p className="mt-4 text-center text-sm text-red-600">
            {message}
          </p>
        )}
      </div>
    </div>
  );
}

export default LoginPage;
