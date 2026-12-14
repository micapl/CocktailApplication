import type { NextFunction, Request, Response } from "express";
import { verifyAccessToken } from "./verifyToken.js";
import { type AuthTokenPayload } from "./signToken.js"
import { JsonWebTokenError } from "jsonwebtoken";

export interface AuthenticatedRequest extends Request {
  user?: AuthTokenPayload;
}

export function requireAuth(req: AuthenticatedRequest, res: Response, next: NextFunction): void {
  const authHeader = req.headers.authorization;
  if (!authHeader || !authHeader.startsWith("Bearer ")) {
    res.status(401).json({ error: "Missing or malformed Authorization header" });
    return;
  }

  const token = authHeader.slice(7).trim();

  try {
    req.user = verifyAccessToken(token);
    next();
  } catch (err) {
    const message = err instanceof JsonWebTokenError ? "Token expired" : "Invalid token";
    res.status(401).json({ error: message });
  }
}