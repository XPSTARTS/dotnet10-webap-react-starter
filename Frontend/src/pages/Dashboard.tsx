import { useAuthStore } from "../store/authStore";

export function Dashboard() {
  const user = useAuthStore((s) => s.user);

  return (
    <div className="mx-auto mt-10 max-w-5xl px-4">
      <h1 className="text-2xl font-semibold text-slate-900">Dashboard</h1>
      <p className="mt-2 text-slate-500">Welcome back, {user?.firstName}!</p>
    </div>
  );
}