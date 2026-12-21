import "server-only";

import { ApiClient } from "@/utils/importer";
import type {
  AuthResponse,
  LoginPayload,
  RegisterPayload,
} from "@/types/auth";

export function login(payload: LoginPayload): Promise<AuthResponse> {
  return ApiClient.getInstance().request<AuthResponse>("/auth/login", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export function register(payload: RegisterPayload): Promise<AuthResponse> {
  return ApiClient.getInstance().request<AuthResponse>("/auth/register", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}
