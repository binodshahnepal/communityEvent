let sceneStarted = false;

export async function startLandingScene(canvasId) {
    if (sceneStarted) {
        return;
    }

    sceneStarted = true;
    const canvas = document.getElementById(canvasId);
    if (!canvas) {
        return;
    }

    const THREE = await import('https://unpkg.com/three@0.160.0/build/three.module.js');
    const renderer = new THREE.WebGLRenderer({ canvas, alpha: true, antialias: true });
    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(45, 1, 0.1, 100);
    camera.position.set(0, 1.2, 5);

    const group = new THREE.Group();
    scene.add(group);

    const colours = [0x2a9d8f, 0xe76f51, 0x457b9d, 0xe9c46a, 0x6a4c93];
    for (let index = 0; index < 14; index++) {
        const geometry = index % 2 === 0
            ? new THREE.BoxGeometry(0.42, 0.42, 0.42)
            : new THREE.IcosahedronGeometry(0.32, 0);
        const material = new THREE.MeshStandardMaterial({
            color: colours[index % colours.length],
            roughness: 0.45,
            metalness: 0.08
        });
        const mesh = new THREE.Mesh(geometry, material);
        const angle = (Math.PI * 2 * index) / 14;
        mesh.position.set(Math.cos(angle) * 1.8, Math.sin(angle) * 0.75, Math.sin(angle) * 1.4);
        group.add(mesh);
    }

    scene.add(new THREE.AmbientLight(0xffffff, 1.4));
    const light = new THREE.DirectionalLight(0xffffff, 2);
    light.position.set(3, 5, 4);
    scene.add(light);

    function resize() {
        const width = canvas.clientWidth || 640;
        const height = canvas.clientHeight || 420;
        renderer.setSize(width, height, false);
        camera.aspect = width / height;
        camera.updateProjectionMatrix();
    }

    function animate() {
        resize();
        group.rotation.y += 0.008;
        group.rotation.x = Math.sin(Date.now() * 0.001) * 0.12;
        renderer.render(scene, camera);
        requestAnimationFrame(animate);
    }

    animate();
}
