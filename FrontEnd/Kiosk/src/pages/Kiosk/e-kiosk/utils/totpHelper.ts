import CryptoJS from "crypto-js";
import { TOTP_STEP_SECONDS, TOTP_LENGTH, Time  } from '../constants/totpExpiry';

class TOTPHelper {
   private readonly STEP_SECONDS: number = TOTP_STEP_SECONDS;
  private readonly TOTP_LENGTH: number = TOTP_LENGTH;

generateTOTP(secretKey: string): string {
  const hardcodedTime = Time
  const timeStep = Math.floor(hardcodedTime / this.STEP_SECONDS);
  return this.generateForStep(secretKey, timeStep);
}

  private generateForStep(secretKey: string, timeStep: number): string {
    // Convert time to 8-byte buffer
    const buffer = new ArrayBuffer(8);
    const view = new DataView(buffer);
    view.setBigInt64(0, BigInt(timeStep), false);

    const message = CryptoJS.lib.WordArray.create(
      new Uint8Array(buffer) as any
    );

    
    const hmac = CryptoJS.HmacSHA1(message, secretKey);

    const hex = hmac.toString(CryptoJS.enc.Hex);

    // Convert hex → bytes
    const hashBytes: number[] = [];
    for (let i = 0; i < hex.length; i += 2) {
      hashBytes.push(parseInt(hex.substring(i, i + 2), 16));
    }

    // Dynamic truncation
    const offset = hashBytes[hashBytes.length - 1] & 0x0f;

    const binary =
      ((hashBytes[offset] & 0x7f) << 24) |
      ((hashBytes[offset + 1] & 0xff) << 16) |
      ((hashBytes[offset + 2] & 0xff) << 8) |
      (hashBytes[offset + 3] & 0xff);

    const otp = binary % 10 ** this.TOTP_LENGTH;

    return otp.toString().padStart(this.TOTP_LENGTH, "0");
  }

  
}

export default TOTPHelper;
