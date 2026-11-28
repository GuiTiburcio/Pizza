// Sem esta lista, todo #[tauri::command] registrado no invoke_handler fica liberado para todas as janelas
// (documentação de capabilities do Tauri v2). Com ela, só estes três existem para o ACL, e cada um precisa
// de permissão explícita na capability "radial".
fn main() {
    tauri_build::try_build(
        tauri_build::Attributes::new().app_manifest(
            tauri_build::AppManifest::new().commands(&["estado_do_menu", "escolher", "cancelar"]),
        ),
    )
    .expect("falha no tauri-build");
}
