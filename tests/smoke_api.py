"""Kiểm chứng 6 API của GameApi bằng HTTP thật. Chạy khi BE đang ở http://localhost:5080."""
import json
import sys
import time
import urllib.error
import urllib.request

BASE = "http://localhost:5080"
results = []


def call(method, path, body=None, token=None, extra_headers=None):
    data = None
    headers = {"Content-Type": "application/json"}
    if body is not None:
        data = json.dumps(body).encode("utf-8")
    if token:
        headers["Authorization"] = "Bearer " + token
    if extra_headers:
        headers.update(extra_headers)
    req = urllib.request.Request(BASE + path, data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(req, timeout=5) as r:
            raw = r.read()
            parsed = json.loads(raw) if raw else None
            return r.status, parsed, dict(r.headers)
    except urllib.error.HTTPError as e:
        raw = e.read()
        parsed = None
        if raw:
            try:
                parsed = json.loads(raw)
            except Exception:
                parsed = raw.decode("utf-8", "replace")
        return e.code, parsed, dict(e.headers)


def check(code, label, got, expected, body=None, extra=None):
    ok = got == expected and (extra is None or extra(body))
    results.append((ok, code, label, got, expected))
    print(("PASS " if ok else "FAIL ") + f"{code} {label}: got {got}, expected {expected}")
    if not ok:
        print("      body:", body)


def main():
    suffix = str(int(time.time()))
    u1, u2 = "smoke_a_" + suffix, "smoke_b_" + suffix
    pwd = "123456"

    check("TC01", "register", call("POST", "/api/auth/register", {"username": u1, "password": pwd})[0], 201)
    check("TC02", "register duplicate", call("POST", "/api/auth/register", {"username": u1, "password": pwd})[0], 409)
    check("TC03", "register short password", call("POST", "/api/auth/register", {"username": "x" + suffix, "password": "123"})[0], 400)
    check("TC04", "login wrong password", call("POST", "/api/auth/login", {"username": u1, "password": "wrong"})[0], 401)
    s, login, _ = call("POST", "/api/auth/login", {"username": u1, "password": pwd})
    check("TC05", "login ok", s, 200, login, lambda b: bool(b and b.get("token")))
    token1 = (login or {}).get("token", "")
    check("TC06", "create without token", call("POST", "/api/characters", {"name": "No Token", "class": "Warrior"})[0], 401)

    s, ch1, _ = call("POST", "/api/characters", {"name": "Hiep Si Rong", "class": "Warrior"}, token1)
    check("TC08", "create character", s, 201, ch1, lambda b: bool(b and b.get("level") == 1 and b.get("hp") == 100))
    char_id = (ch1 or {}).get("id")
    check("TC09", "create empty name", call("POST", "/api/characters", {"name": "", "class": "Warrior"}, token1)[0], 400)

    check("TC10", "update own character",
          call("PUT", f"/api/characters/{char_id}", {"name": "Hiep Si Rong", "class": "Paladin", "level": 5, "hp": 250}, token1)[0], 200)
    check("TC11", "update level 0",
          call("PUT", f"/api/characters/{char_id}", {"name": "Hiep Si Rong", "class": "Paladin", "level": 0, "hp": 250}, token1)[0], 400)
    check("ASM1-missing-hp", "update missing hp",
          call("PUT", f"/api/characters/{char_id}", {"name": "Hiep Si Rong", "class": "Paladin", "level": 5}, token1)[0], 400)

    check("TC01b", "register account B", call("POST", "/api/auth/register", {"username": u2, "password": pwd})[0], 201)
    _, login2, _ = call("POST", "/api/auth/login", {"username": u2, "password": pwd})
    token2 = (login2 or {}).get("token", "")
    s, ch2, _ = call("POST", "/api/characters", {"name": "Phu Thu A", "class": "Mage"}, token2)
    check("TC12-setup", "create B character", s, 201)
    other_id = (ch2 or {}).get("id")
    s, body, _ = call("PUT", f"/api/characters/{other_id}", {"name": "Ten Hop Le", "class": "Mage", "level": 2, "hp": 100}, token1)
    check("TC12", "update other account character", s, 404, body, lambda b: b and "Không tìm thấy nhân vật của bạn" in str(b))

    check("A01", "GET without token", call("GET", "/api/characters")[0], 401)
    s, lst, _ = call("GET", "/api/characters", token=token1)
    check("A02", "GET mine", s, 200, lst, lambda b: isinstance(b, list) and len(b) >= 1)
    _, lst2, _ = call("GET", "/api/characters", token=token2)
    check("A03", "GET other account", 200, 200, lst2, lambda b: isinstance(b, list) and all(c.get("id") != char_id for c in b))
    s, body, _ = call("DELETE", f"/api/characters/{char_id}", token=token2)
    check("A04", "delete other account", s, 404, body, lambda b: b and "Không tìm thấy nhân vật của bạn" in str(b))
    _, lst3, _ = call("GET", "/api/characters", token=token1)
    check("A04-still-there", "character survives", 200, 200, lst3, lambda b: any(c.get("id") == char_id for c in b))
    check("A05", "delete own", call("DELETE", f"/api/characters/{char_id}", token=token1)[0], 204)
    check("A06", "delete again", call("DELETE", f"/api/characters/{char_id}", token=token1)[0], 404)
    _, lst4, _ = call("GET", "/api/characters", token=token1)
    check("A07", "GET after delete", 200, 200, lst4, lambda b: all(c.get("id") != char_id for c in b))

    s, _, hdrs = call("OPTIONS", "/api/characters", extra_headers={
        "Origin": "http://localhost:3000",
        "Access-Control-Request-Method": "GET",
        "Access-Control-Request-Headers": "authorization,content-type",
    })
    check("CORS", "preflight allows FE origin", s, 204, hdrs,
          lambda h: h.get("Access-Control-Allow-Origin") == "http://localhost:3000")

    failed = [r for r in results if not r[0]]
    print(f"\n{len(results) - len(failed)}/{len(results)} passed")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
