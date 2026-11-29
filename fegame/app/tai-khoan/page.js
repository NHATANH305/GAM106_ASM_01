"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { callApi, getToken, getUsername, logout } from "@/lib/api";

export default function TaiKhoanPage() {
  const router = useRouter();
  const [username, setUsername] = useState("");
  const [characters, setCharacters] = useState([]);
  const [status, setStatus] = useState("loading");
  const [error, setError] = useState("");
  const [createError, setCreateError] = useState("");
  const [busy, setBusy] = useState(false);

  const load = useCallback(async () => {
    setStatus("loading");
    setError("");
    try {
      const list = await callApi("/api/characters");
      setCharacters(list);
      setStatus(list.length ? "data" : "empty");
    } catch (err) {
      if (err.status === 401) {
        logout();
        router.replace("/dang-nhap");
        return;
      }
      setError(err.message);
      setStatus("error");
    }
  }, [router]);

  useEffect(() => {
    if (!getToken()) {
      router.replace("/dang-nhap");
      return;
    }
    // eslint-disable-next-line react-hooks/set-state-in-effect -- đọc tên tài khoản từ localStorage sau khi trang mở
    setUsername(getUsername() ?? "");
    load();
  }, [router, load]);

  async function handleCreate(event) {
    event.preventDefault();
    setBusy(true);
    setCreateError("");
    const form = event.currentTarget;
    const data = new FormData(form);
    try {
      const created = await callApi("/api/characters", "POST", {
        name: data.get("name"),
        class: data.get("class"),
      });
      setCharacters((current) => [...current, created]);
      setStatus("data");
      form.reset();
    } catch (err) {
      if (err.status === 401) {
        logout();
        router.replace("/dang-nhap");
        return;
      }
      setCreateError(err.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete(character) {
    if (!window.confirm(`Xóa nhân vật ${character.name} ? Không khôi phục được.`)) return;
    try {
      await callApi(`/api/characters/${character.id}`, "DELETE");
      const remaining = characters.filter((c) => c.id !== character.id);
      setCharacters(remaining);
      setStatus(remaining.length ? "data" : "empty");
    } catch (err) {
      if (err.status === 401) {
        logout();
        router.replace("/dang-nhap");
        return;
      }
      window.alert(err.message);
    }
  }

  function handleLogout() {
    logout();
    router.push("/");
  }

  return (
    <>
      <h1>Tài khoản {username}</h1>

      <div className="form-card">
        <h2>Tạo nhân vật</h2>
        <form onSubmit={handleCreate}>
          <label>
            Tên nhân vật
            <input name="name" minLength={2} maxLength={50} required />
          </label>
          <label>
            Lớp
            <select name="class" defaultValue="Warrior" required>
              <option value="Warrior">Warrior</option>
              <option value="Mage">Mage</option>
              <option value="Archer">Archer</option>
            </select>
          </label>
          <button className="btn btn-primary" type="submit" disabled={busy}>
            {busy ? "Đang gửi…" : "Tạo nhân vật"}
          </button>
        </form>
        {createError && <p className="error">{createError}</p>}
      </div>

      <section>
        <h2>Nhân vật của bạn</h2>
        {status === "loading" && <p className="muted">Đang tải…</p>}
        {status === "error" && (
          <>
            <p className="error">{error}</p>
            <button className="btn" type="button" onClick={load}>Thử lại</button>
          </>
        )}
        {status === "empty" && <p className="muted">Chưa có nhân vật nào. Hãy tạo nhân vật đầu tiên.</p>}
        {status === "data" && (
          <table>
            <thead>
              <tr>
                <th>Tên</th>
                <th>Lớp</th>
                <th className="number">Cấp</th>
                <th className="number">HP</th>
                <th><span className="sr-only">Thao tác</span></th>
              </tr>
            </thead>
            <tbody>
              {characters.map((character) => (
                <tr key={character.id}>
                  <td>{character.name}</td>
                  <td>{character.class}</td>
                  <td className="number">{character.level}</td>
                  <td className="number">{character.hp}</td>
                  <td>
                    <button
                      className="btn btn-danger"
                      type="button"
                      aria-label={`Xóa ${character.name}`}
                      onClick={() => handleDelete(character)}
                    >
                      Xóa
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>

      <p><button className="btn" type="button" onClick={handleLogout}>Đăng xuất</button></p>
    </>
  );
}
