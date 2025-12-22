import React, { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import TvLayout from './TvLayout';
import { generateJwtTokenApi } from '../../api/displayApi';
import { saveDisplayConfig, isDisplayAuthenticated } from './utils/displayStorage';

export default function DisplayHome() {
  const navigate = useNavigate();
  const inputRef = useRef<HTMLInputElement>(null);

  const [code, setCode] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    if (isDisplayAuthenticated()) {
      navigate('/Display', { replace: true });
    }
  }, [navigate]);

// autofocus
  useEffect(() => {
    const timer = setTimeout(() => {
      inputRef.current?.focus();
    }, 300);

    return () => clearTimeout(timer);
  }, []);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    if (!code.trim()) {
      setError('Please enter a display code');
      return;
    }

    setLoading(true);
    setError('');

    try {
      const token = await generateJwtTokenApi(code);
      saveDisplayConfig(token);
      navigate('/display', { replace: true });
    } catch {
      setError('Invalid display code. Please try again.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <TvLayout>
      <div className="flex flex-col gap-8">
        <div className="text-center">
          <h1 className="text-4xl font-bold text-gray-900">Display Setup</h1>
          <p className="text-xl text-gray-600 mt-4">
            Enter the display code shown in the admin panel
          </p>
        </div>

        <form onSubmit={handleSubmit} className="flex flex-col gap-6">
          <div>
            <label className="block text-xl text-gray-700 mb-2">
              Display Code
            </label>
            <input
              ref={inputRef}
              type="text"
              value={code}
              onChange={(e) => setCode(e.target.value)}
              disabled={loading}
              autoComplete="off"
              className="w-full border border-gray-400 rounded-md px-4 py-4 text-2xl outline-none"
            />
          </div>

          {error && (
            <div className="border border-red-400 bg-red-100 p-4 rounded-md">
              <p className="text-xl text-red-700">{error}</p>
            </div>
          )}

          <button
            type="submit"
            disabled={loading}
            className="bg-blue-600 text-white text-2xl font-semibold py-4 rounded-md border border-blue-700"
          >
            {loading ? 'Connecting…' : 'Connect Display'}
          </button>
        </form>

        <div className="border-t border-gray-300 pt-6">
          <p className="text-lg text-center text-gray-500">
            Contact your administrator if you need help
          </p>
        </div>
      </div>
    </TvLayout>
  );
}
