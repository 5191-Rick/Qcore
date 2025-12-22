import { useState, useEffect } from 'react';
import TOTPHelper from '../utils/totpHelper';
import { getKioskSecretKey } from '../utils/kioskStorage';

function useTOTPWithSecret() {
  const [totp, setTotp] = useState('');
  const [hasSecret, setHasSecret] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const secretKey = getKioskSecretKey();
    if (!secretKey) {
      setHasSecret(false);
      setError('No secret key found. Please sign in first.');
      return;
    }

    try {
      const helper = new TOTPHelper();
      const code = helper.generateTOTP(secretKey);
      setTotp(code);
      setHasSecret(true);
    } catch (err) {
      setError('Failed to generate TOTP');
    }
  }, []);

  return {
    totp,
    remainingSeconds: 0,
    isGenerating: false,
    hasSecret,
    error,
  };
}

export default useTOTPWithSecret;
