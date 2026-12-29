
import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
    testDir: './specs',
    fullyParallel: false,
    timeout: 120000,
    reporter: [
        ['list'],
        ['html', { outputFolder: 'playwright-report', open: 'never' }]
    ],
    use: {
        baseURL: 'http://localhost:3000',
        browserName: 'chromium',
        headless: false,
        launchOptions: {
            slowMo: 400
        },
        screenshot: 'on',
        video: 'on',
        trace: 'on'
    },
    projects: [
        {
            name: 'chromium',
            use: { ...devices['Desktop Chrome'] }
        }
    ]
});
