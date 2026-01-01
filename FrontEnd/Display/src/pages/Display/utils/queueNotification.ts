let doorbellAudio: HTMLAudioElement | null = null;

export function initDoorbellAudio() {
  if (!doorbellAudio) {
    doorbellAudio = new Audio('/sounds/doorbell.wav');
    doorbellAudio.preload = 'auto';
  }
}

export function playDoorbell() {
  if (!doorbellAudio) return;

  try {
    doorbellAudio.pause();
    doorbellAudio.currentTime = 0;
    doorbellAudio.play().catch(err => {
      console.error('Failed to play sound:', err);
    });
  } catch (err) {
    console.error('Audio error:', err);
  }

  
}

export const flashOnly = (
  queueNumber: string,
  setFlash: React.Dispatch<React.SetStateAction<string[]>>
): void => {
  setFlash(prev => [...prev, queueNumber]);

  setTimeout(() => {
    setFlash(prev => prev.filter(q => q !== queueNumber));
  }, 6000);
};


export const flashAndSound = (
  queueNumber: string,
  setFlash: React.Dispatch<React.SetStateAction<string[]>>
): void => {
  playDoorbell();
  flashOnly(queueNumber, setFlash);
};
