import { create } from "zustand";
import api from "../api/client";
import type { User, LoginRequest, RegisterRequest, TokenResponse } from "../types";

interface AuthStore {
  user: User | null;
  loading: boolean;
  isAuthenticated: boolean;
  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => void;
  checkAuth: () => Promise<void>;
}

export const useAuthStore = create<AuthStore>((set) => ({
  user: null,
  loading: true,
  isAuthenticated: false,

  login: async (data) => {
    const response = await api.post<TokenResponse>("/api/auth/login", data);
    localStorage.setItem("tokens", JSON.stringify(response.data));
    
    const userRes = await api.get<User>("/api/auth/me");
    set({ user: userRes.data, isAuthenticated: true, loading: false });
  },

  register: async (data) => {
    await api.post("/api/auth/register", data);
  },

  logout: () => {
    localStorage.removeItem("tokens");
    set({ user: null, isAuthenticated: false, loading: false });
  },

  checkAuth: async () => {
    try {
      const tokens = localStorage.getItem("tokens");
      if (tokens) {
        const userRes = await api.get<User>("/api/auth/me");
        set({ user: userRes.data, isAuthenticated: true, loading: false });
      } else {
        set({ loading: false });
      }
    } catch {
      localStorage.removeItem("tokens");
      set({ loading: false });
    }
  },
}));