/** @type {import('tailwindcss').Config} */

const plugin = require('tailwindcss/plugin')

module.exports = {
    content: ["./**/*.{razor,cshtml,html,css}"],
    theme: {
        colors: {
            accent: {
                "beige": "#F2EFBD",
                "green": "#CCE221"
            },
            brand: {
                "blue-primary": "#22283E",
                "blue-secondary": "#081459",
                "light-blue-primary": "#09A1FF",
                "light-blue-secondary": "#4ABFD9",
                "green": "#83A603",
                "light-green": "#8DDBA9"
            },
            semantic: {
                success: "#83A603",
                info: "#09A1FF",
                warning: "#D9CB04",
                error: "#F0776E"
            },
            neutral: {
                "black": "#222222",
                "dark-gray": "#ABB7C2",
                "gray": "#BDC8C4",
                "light-gray": "#F7F7F7",
                "white": "#FFFFFF",
            },
        },
        fontSize: {
            base: ["1rem", "1.25rem"], //16 px 20 px
            xxs: ["0.625rem", "0.625rem"], //10 px 10 px
            xs: ["0.75rem", "1.125rem"], //12 px 18 px
            sm: ["0.875rem", "1.3rem"], //14 px 21 px
            md: ["1.125rem", "1.6875rem"], //18 px 27 px
            lg: ["1.25rem", "1.875rem"], //20 px 30 px
            xl: ["1.375rem", "2.0625rem"], //22 px 33 px
            "2xl": ["1.5rem", "2.25rem"], //24 px 36 px
            "3xl": ["1.75rem", "2.625rem"], //28 px 42 px
            "4xl": ["1.875rem", "2.8125rem"], //30 px 45 px
        },
        screens: {
            sm: "640px",
            md: "768px",
            lg: "1024px",
            xl: "1280px",
            xxl: "1900px",
        },
        extend: {},
    },
    plugins: [
        require("@tailwindcss/forms")(),
        plugin(function ({ addBase, theme, addCompontents }) {
            addBase({
                h1: { fontSize: theme("fontSize.4xl") },
                h2: { fontSize: theme("fontSize.3xl") },
                h3: { fontSize: theme("fontSize.2xl") },
                h4: { fontSize: theme("fontSize.xl") },
                h5: { fontSize: theme("fontSize.lg") },
                label: { fontSize: theme("fontSize.md") },
                p: { fontSize: theme("fontSize.base") },
                span: { fontSize: theme("fontSize.xs") },
                '.scrollbar::-webkit-scrollbar': {
                    height: '4px',
                    width: '4px',
                },
                '.scrollbar::-webkit-scrollbar-track': {
                    borderRadius: '8px',
                    backgroundColor: '#ECECEE',
                },
                '.scrollbar::-webkit-scrollbar-thumb': {
                    borderRadius: '8px',
                    border: '1px solid #ECECEE',
                    backgroundColor: '#A7DCFC',
                },
                '.scrollbar::-webkit-scrollbar-thumb:hover': {
                    backgroundColor: '#09A1FF',
                },
            });
        }),
    ]
};
