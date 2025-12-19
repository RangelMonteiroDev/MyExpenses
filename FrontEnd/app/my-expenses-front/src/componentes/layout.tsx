import { Menu } from "./menu";

export function Layout({ children }: { children: React.ReactNode }) {
  return (
    <>
      <Menu />
      <main style={{ padding: "20px" }}>
        {children}
      </main>
    </>
  );
}