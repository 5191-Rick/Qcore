export const flashOnly = (
  queueNumber: string,
  setFlash: React.Dispatch<React.SetStateAction<string[]>>
): void => {
  setFlash((prev) => [...prev, queueNumber]);
  setTimeout(() => {
    setFlash((prev) => prev.filter((q) => q !== queueNumber));
  }, 6000);
};

export const flashAndSound = (
  queueNumber: string,
  setFlash: React.Dispatch<React.SetStateAction<string[]>>
): void => {
  // Play doorbell sound
  const audio = new Audio('/sounds/doorbell.wav');
  audio.play().catch((err) =>
    console.error('Failed to play sound:', err)
  );

  // Create text-to-speech announcement
  const utterance = new SpeechSynthesisUtterance(`Now serving ${queueNumber}`);
  utterance.lang = 'en-US';
  utterance.rate = 0.5;

  // Speak after a short delay
  setTimeout(() => {
    window.speechSynthesis.speak(utterance);
  }, 1000);

  // Trigger the flash effect
  flashOnly(queueNumber, setFlash);
};