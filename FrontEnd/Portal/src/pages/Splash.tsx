import { motion } from 'framer-motion';

interface SplashScreenProps {
  onFinish: () => void;
  moveUp?: boolean;
}

function SplashScreen({ onFinish, moveUp = false }: SplashScreenProps) {
  return (
    <div className="min-h-screen flex items-center justify-center bg-white relative">
      <motion.img
        src="/images/singlife.png"
        className="max-w-[10000px]"
        initial={
          moveUp
            ? { y: 0, rotate: 0 }
            : { scale: 0.6, rotate: 0 }
        }
        animate={
          moveUp
            ? { y: -180, rotate: 0 }  
            : { scale: 1, rotate: 360 }
        }
        transition={{
          duration: moveUp ? 0.6 : 1.2,
          ease: 'easeInOut',
        }}
        onAnimationComplete={onFinish}
      />
    </div>
  );
}

export default SplashScreen;
