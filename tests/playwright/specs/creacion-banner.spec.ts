
import { test, expect } from '@playwright/test';

test('Crear banner y validar su publicación', async ({ page }) => {

    test.setTimeout(0);

    // Datos de prueba
    const contenido = {
        usuario: 'Admin23',
        password: '123',
        titulo: 'Banner Prueba Playwright',
        descripcion: 'Contenido creado mediante una prueba automatizada.',
        duracion: 10,
        imagen: 'fixtures/banner-prueba.jpg' // TODO: Agregar el archivo de imagen en la carpeta fixtures
    };

    // 1. Abrir la aplicación
    await page.goto('/');

    // 2. Abrir el modal de inicio de sesión
    await page.locator('.button_auth').click();

    // 3. Ingresar credenciales
    await page.locator('#Username').fill(contenido.usuario);
    await page.locator('#Password').fill(contenido.password);
    await page.locator('#loginModal button[type="submit"]').click();

    // 4. Confirmar ingreso al administrador
    await page.waitForURL('**/admin');

    // 5. Abrir formulario de creación
    await page.locator(
        '[data-bs-target="#createContentModalBT"]'
    ).click();

    const modal = page.locator('#createContentModalBT');
    const form = modal.locator('form');

    // 6. Diligenciar campos
    await form.locator('input[name="CtoTitulo"]').fill(contenido.titulo);
    await form.locator('input[name="CtoBanner"]').setInputFiles(contenido.imagen);
    await form.locator('textarea[name="CtoTextoBanner"]').fill(contenido.descripcion);
    await form.locator('input[name="CtoDurationBanner"]').fill(String(contenido.duracion));

    // 7. Enviar formulario
    await form.getByRole('button', { name: 'Enviar' }).click();

    // 8. Verificar cierre del modal
    await expect(modal).toBeHidden();


    /* -----------------------------------------
    * 2do Caso de Prueba
    ----------------------------------------- */
    
    await page.pause();

    /* -------------------------------------- */

    // 9. Retornar a la página principal
    await page.goto('/');

    // 10. Validar publicación del contenido
    const titulo = page.locator('.content_header h2');
    await expect(titulo).toContainText(contenido.titulo);

    
    // 11. Identificar el contador
    const contador = page.locator('.timeleft');

    await expect(contador).toBeVisible();
    await expect(contador).toHaveText(`${contenido.duracion}s`);

    // Guardar el título inicial
    const tituloInicial = (await titulo.innerText()).trim();

    // 12. Esperar hasta que el contador llegue a 1s o 0s
    await expect.poll(
        async () => {
            const valor = (await contador.innerText()).trim();
            return Number(valor.replace('s', ''));
        },
        { timeout: (contenido.duracion + 10) * 1000 }
    ).toBeLessThanOrEqual(1);

    // 13. Validar que el reproductor cambie de contenido
    await expect.poll(
        async () => (await titulo.innerText()).trim(),
        { timeout: 3000 }
    ).not.toBe(tituloInicial);

    const tituloSiguiente = (await titulo.innerText()).trim();

    console.log(`Contenido inicial: ${tituloInicial}`);
    console.log(`Contenido siguiente: ${tituloSiguiente}`);
    console.log('El reproductor cambió de contenido al finalizar la duración configurada.');

});
