import { useState } from 'react';
import SplashScreen from './Splash';
import LoginPage from './LoginPage';

function AuthPage() {
  const [phase, setPhase] = useState<'splash' | 'move' | 'login'>('splash');

  return (
    <>
      {phase === 'splash' && (
        <SplashScreen onFinish={() => setPhase('move')} />
      )}

      {phase === 'move' && (
        <SplashScreen moveUp onFinish={() => setPhase('login')} />
      )}

      {phase === 'login' && <LoginPage />}
    </>
  );
}

export default AuthPage;
