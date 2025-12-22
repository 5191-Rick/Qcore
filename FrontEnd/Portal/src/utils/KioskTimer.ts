class KioskTimer {
  private timeoutDuration: number;
  private onTimeout: (() => void) | null;
  private timeoutId: NodeJS.Timeout | null;
  private isActive: boolean;
 
  private isWarningShown: boolean;

  constructor(timeoutDuration: number, onTimeout?: (() => void) | null) {
    this.timeoutDuration = timeoutDuration;
    this.onTimeout = onTimeout || null;
    
    // Timer ID
    this.timeoutId = null;
    
    // Warning callbacks
   
    this.isWarningShown = false;
    
    // Bind methods to maintain 'this' context
    this.handleUserActivity = this.handleUserActivity.bind(this);
    
    // Track if timer is running
    this.isActive = false;
  }

 
  start(): void {
    this.isActive = true;
    this.resetTimer();
    this.attachEventListeners();
  }

  
  stop(): void {
    this.isActive = false;
    this.clearTimer();
    this.removeEventListeners();
  }

  resetTimer(): void {
    if (!this.isActive) return;
    
    this.clearTimer();
    
    // Set timeout timer
    this.timeoutId = setTimeout(() => {
      this.triggerTimeout();
    }, this.timeoutDuration);
  }

 
  handleUserActivity(): void {
    if (this.isActive) {
      this.resetTimer();
    }
  }

  /**
   * Clear timer
   */
  clearTimer(): void {
    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
      this.timeoutId = null;
    }
  }

  triggerTimeout(): void {
    if (!this.isActive) return;
    
    console.log('Timeout: Redirecting to home due to inactivity');
    
    if (this.onTimeout) {
      this.onTimeout();
    }
    
    // Stop the timer after timeout
    this.stop();
  }

  attachEventListeners(): void {
    // Touch events (primary for kiosk)
    document.addEventListener('touchstart', this.handleUserActivity, { passive: true });
    document.addEventListener('touchmove', this.handleUserActivity, { passive: true });
    document.addEventListener('touchend', this.handleUserActivity, { passive: true });

    document.addEventListener('click', this.handleUserActivity);

  }


  removeEventListeners(): void {
    // Touch events
    document.removeEventListener('touchstart', this.handleUserActivity);
    document.removeEventListener('touchmove', this.handleUserActivity);
    document.removeEventListener('touchend', this.handleUserActivity);
   
    document.removeEventListener('click', this.handleUserActivity);

  }




  getIsActive(): boolean {
    return this.isActive;
  }

  getIsWarningShown(): boolean {
    return this.isWarningShown;
  }


  setTimeoutDuration(duration: number): void {
    this.timeoutDuration = duration;
    if (this.isActive) {
      this.resetTimer();
    }
  }
}

export default KioskTimer;