"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { callApi, saveLogin } from "@/lib/api";

export default function DangNhapPage() {
  const router = useRouter();
  const [busy, setBusy] = useState("");
  const [loginError, setLoginError] = useState("");
  const [registerMessage, setRegisterMessage] = useState(null);

  async function handleLogin(event) {
    event.preventDefault();
    setBusy("login");
    setLoginError("");
    const data = new FormData(event.currentTarget);
    try {
      const result = await callApi("/api/auth/login", "POST", {
        username: data.get("username"),
        password: data.get("password"),
      });
      saveLogin(result.token, result.username);
      router.push("/tai-khoan");
    } catch (err) {
      setLoginError(err.message);
    } finally {
      setBusy("");
    }
  }

  async function handleRegister(event) {
    event.preventDefault();
    setBusy("register");
    setRegisterMessage(null);
    const form = event.currentTarget;
    const data = new FormData(form);
    try {
      const result = await callApi("/api/auth/register", "POST", {
        username: data.get("username"),
        password: data.get("password"),
      });
      form.reset();
      setRegisterMessage({ ok: true, text: `Đã tạo tài khoản ${result.username}. Hãy đăng nhập ở form bên cạnh.` });
    } catch (err) {
      setRegisterMessage({ ok: false, text: err.message });
    } finally {
      setBusy("");
    }
  }

  return (
    <>
      <h1>Đăng nhập hoặc tạo tài khoản</h1>
      <div className="form-grid">
        <div className="form-card">
          <h2>Đăng nhập</h2>
          <form onSubmit={handleLogin}>
            <label>
              Tên đăng nhập
              <input name="username" autoComplete="username" required />
            </label>
            <label>
              Mật khẩu
              <input name="password" type="password" autoComplete="current-password" required />
            </label>
            <button className="btn btn-primary" type="submit" disabled={busy !== ""}>
              {busy === "login" ? "Đang gửi…" : "Đăng nhập"}
            </button>
          </form>
          {loginError && <p className="error">{loginError}</p>}
        </div>

        <div className="form-card">
          <h2>Tạo tài khoản</h2>
          <form onSubmit={handleRegister}>
            <label>
              Tên đăng nhập
              <input name="username" autoComplete="username" minLength={3} maxLength={50} required />
            </label>
            <label>
              Mật khẩu
              <input name="password" type="password" autoComplete="new-password" minLength={6} maxLength={100} required />
            </label>
            <button className="btn" type="submit" disabled={busy !== ""}>
              {busy === "register" ? "Đang gửi…" : "Tạo tài khoản"}
            </button>
          </form>
          {registerMessage && (
            <p className={registerMessage.ok ? "success" : "error"}>{registerMessage.text}</p>
          )}
        </div>
      </div>
    </>
  );
}
