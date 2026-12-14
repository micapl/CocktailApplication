import jwt, { type JwtPayload } from "jsonwebtoken";
import type { AuthTokenPayload } from "./signToken.js";

const JWT_SECRET = process.env.JWT_SECRET!;

function isAuthTokenPayload(decoded: string | JwtPayload): decoded is AuthTokenPayload & JwtPayload {
  return (
    typeof decoded === "object" &&
    decoded !== null &&
    typeof decoded.sub === "number" &&
    typeof decoded.email === "string" &&
    typeof decoded.role === "string"
  );
}

export function verifyAccessToken(token: string): AuthTokenPayload {
  const decoded = jwt.verify(token, JWT_SECRET, {
    algorithms: ["HS256"],
    issuer: "auth.example.com",
    audience: "api.example.com",
  });

  if (!isAuthTokenPayload(decoded)) {
    throw new Error("Invalid token payload shape");
  }

  return {
    sub: decoded.sub,
    email: decoded.email,
    role: decoded.role,
  };
}