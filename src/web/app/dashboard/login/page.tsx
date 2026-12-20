import LoginForm from "@/ui/login/login-form";
import RegisterForm from "@/ui/login/register-form";

type LoginPageProps = {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
};

export default async function LoginPage({ searchParams }: LoginPageProps) {
  const { mode } = await searchParams;

  return mode === "register" ? <RegisterForm /> : <LoginForm />;
}