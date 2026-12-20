"use server";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { ApiError, fetchFromAuthApi } from "@/utils/importer";
import type {
  AuthActionState,
  AuthResponse,
  LoginPayload,
  RegisterPayload,
} from "@/types/auth";

function getAuthError(
  error: unknown,
  messages: Partial<Record<number, string>>
): AuthActionState {
  if (!(error instanceof ApiError)) {
    throw error;
  }

  if (error.status >= 500) {
    return { error: "The service is temporarily unavailable. Please try again." };
  }

  return {
    error: messages[error.status] ?? "Unable to complete your request. Please try again.",
  };
}

async function storeTokensAndRedirect(auth: AuthResponse): Promise<never> {
  const cookieStore = await cookies();
  const cookieOptions = {
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax" as const,
    path: "/",
  };

  cookieStore.set("accessToken", auth.accessToken, cookieOptions);
  cookieStore.set("refreshToken", auth.refreshToken, cookieOptions);

  redirect("/dashboard/home");
}

export async function loginAction(
  _previousState: AuthActionState,
  formData: FormData
): Promise<AuthActionState> {
  const email = formData.get("email");
  const password = formData.get("password");

  if (typeof email !== "string" || !email.trim() || typeof password !== "string" || !password) {
    return { error: "Enter your email and password." };
  }

  const payload: LoginPayload = { email: email.trim(), password };
  let auth: AuthResponse;

  try {
    auth = await fetchFromAuthApi<AuthResponse>("/auth/login", {
      method: "POST",
      body: JSON.stringify(payload),
    });
  } catch (error) {
    return getAuthError(error, {
      400: "Check your email and password, then try again.",
      401: "The email or password is incorrect.",
      403: "This account is suspended. Contact support for help.",
    });
  }

  return storeTokensAndRedirect(auth);
}

export async function registerAction(
  _previousState: AuthActionState,
  formData: FormData
): Promise<AuthActionState> {
  const username = formData.get("username");
  const email = formData.get("email");
  const password = formData.get("password");

  if (
    typeof username !== "string" ||
    !username.trim() ||
    typeof email !== "string" ||
    !email.trim() ||
    typeof password !== "string" ||
    !password
  ) {
    return { error: "Enter a username, email, and password." };
  }

  const payload: RegisterPayload = {
    username: username.trim(),
    email: email.trim(),
    password,
  };
  let auth: AuthResponse;

  try {
    auth = await fetchFromAuthApi<AuthResponse>("/auth/register", {
      method: "POST",
      body: JSON.stringify(payload),
    });
  } catch (error) {
    return getAuthError(error, {
      400: "Check your details and try again.",
      409: "That email or username is already in use.",
    });
  }

  return storeTokensAndRedirect(auth);
}
