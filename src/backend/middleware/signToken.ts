import { config } from "dotenv";
import jwt, { type SignOptions } from "jsonwebtoken";

export interface AuthTokenPayload {
  sub: number;
  email: string;
  role: string;
}
config({ path: '.env' });


export function signAccessToken(payload: AuthTokenPayload): string {
    const JWT_SECRET = process.env.JWT_SECRET!;
    if (!JWT_SECRET) {
        throw new Error("Missing JWT_SECRET environment variable");
    }
    const options: SignOptions = {
        algorithm: "HS256",
        expiresIn: "15m",
        issuer: "auth.example.com",
        audience: "api.example.com",
    };

  return jwt.sign(payload, JWT_SECRET, options);
}