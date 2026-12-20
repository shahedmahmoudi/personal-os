import SwiftUI

struct SettingsView: View {

    @Environment(AppState.self)
    private var appState

    var body: some View {
        Form {
            Section("Application") {
                Toggle(
                    "Demo Mode",
                    isOn: Binding(
                        get: { appState.isDemoMode },
                        set: { appState.setDemoMode($0) }
                    )
                )
            }
        }
        .navigationTitle("Settings")
    }
}

#Preview {
    SettingsView()
        .environment(AppState())
}