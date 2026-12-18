(() => {
    const layer = document.getElementById("story-rat-roam");
    if (!layer || window.matchMedia("(prefers-reduced-motion: reduce)").matches) return;

    const assets = [
        "/images/Rats/rat%20black.png",
        "/images/Rats/Rat%20brown.png",
        "/images/Rats/rat%20white.png"
    ];
    const ratSize = { width: 72, height: 54 };
    const rats = [];
    let lastFrame = 0;

    const randomBetween = (min, max) => min + Math.random() * (max - min);

    const setDirection = rat => {
        const angle = randomBetween(0, Math.PI * 2);
        const speed = randomBetween(45, 80);
        rat.vx = Math.cos(angle) * speed;
        rat.vy = Math.sin(angle) * speed;
        rat.image.style.transform = rat.vx < 0 ? "scaleX(-1)" : "none";
        rat.nextTurn = performance.now() + randomBetween(900, 2200);
    };

    const bounds = () => ({
        maxX: Math.max(0, window.innerWidth - ratSize.width),
        maxY: Math.max(0, window.innerHeight - ratSize.height)
    });

    for (let index = 0; index < 4; index++) {
        const image = document.createElement("img");
        image.className = "story-rat";
        image.alt = "";
        image.draggable = false;
        image.src = assets[Math.floor(Math.random() * assets.length)];
        const tint = Math.floor(randomBetween(0, 360));
        image.style.filter = `hue-rotate(${tint}deg) saturate(1.25)`;
        layer.append(image);

        const limits = bounds();
        const rat = {
            image,
            x: randomBetween(0, limits.maxX),
            y: randomBetween(0, limits.maxY),
            vx: 0,
            vy: 0,
            nextTurn: 0,
            nextDash: performance.now() + randomBetween(2200, 5000),
            dashUntil: 0,
            nextJump: performance.now() + randomBetween(900, 2400),
            fightUntil: 0,
            fightCooldown: 0
        };
        setDirection(rat);
        rats.push(rat);
    }

    const startFight = (first, second, now) => {
        const duration = 850;
        first.fightUntil = second.fightUntil = now + duration;
        first.fightCooldown = second.fightCooldown = now + 3200;
        first.image.classList.add("is-fighting");
        second.image.classList.add("is-fighting");
        first.vx = second.vx = first.vy = second.vy = 0;
        first.image.style.transform = first.x <= second.x ? "scaleX(1)" : "scaleX(-1)";
        second.image.style.transform = second.x <= first.x ? "scaleX(1)" : "scaleX(-1)";
    };

    const animate = now => {
        const delta = lastFrame ? Math.min((now - lastFrame) / 1000, 0.05) : 0;
        lastFrame = now;
        const limits = bounds();

        for (const rat of rats) {
            if (rat.fightUntil > now) continue;
            if (rat.image.classList.contains("is-fighting")) {
                rat.image.classList.remove("is-fighting");
                setDirection(rat);
            }
            if (now >= rat.nextTurn) setDirection(rat);
            if (now >= rat.nextDash) {
                const angle = Math.atan2(rat.vy, rat.vx) + randomBetween(-0.9, 0.9);
                const burstSpeed = randomBetween(130, 190);
                rat.vx = Math.cos(angle) * burstSpeed;
                rat.vy = Math.sin(angle) * burstSpeed;
                rat.dashUntil = now + randomBetween(180, 300);
                rat.nextDash = now + randomBetween(2600, 5200);
                rat.image.classList.add("is-twitching");
                window.setTimeout(() => rat.image.classList.remove("is-twitching"), 400);
            } else if (rat.dashUntil && now >= rat.dashUntil) {
                const angle = Math.atan2(rat.vy, rat.vx);
                const speed = randomBetween(45, 80);
                rat.vx = Math.cos(angle) * speed;
                rat.vy = Math.sin(angle) * speed;
                rat.dashUntil = 0;
            }
            if (now >= rat.nextJump) {
                const jumpingForward = Math.random() < 0.5;
                rat.image.classList.remove("is-jumping-front", "is-jumping-back");
                rat.image.classList.add(jumpingForward ? "is-jumping-front" : "is-jumping-back");
                window.setTimeout(() => rat.image.classList.remove("is-jumping-front", "is-jumping-back"), 560);
                rat.nextJump = now + randomBetween(1400, 3800);
            }

            rat.vx += randomBetween(-8, 8) * delta;
            rat.vy += randomBetween(-8, 8) * delta;
            const currentSpeed = Math.hypot(rat.vx, rat.vy);
            const maximumSpeed = rat.dashUntil > now ? 210 : 95;
            if (currentSpeed > maximumSpeed) {
                rat.vx = rat.vx / currentSpeed * maximumSpeed;
                rat.vy = rat.vy / currentSpeed * maximumSpeed;
            }
            rat.x += rat.vx * delta;
            rat.y += rat.vy * delta;
            if (rat.x < 0 || rat.x > limits.maxX) {
                rat.x = Math.max(0, Math.min(limits.maxX, rat.x));
                rat.vx *= -1;
                rat.image.style.transform = rat.vx < 0 ? "scaleX(-1)" : "none";
            }
            if (rat.y < 0 || rat.y > limits.maxY) {
                rat.y = Math.max(0, Math.min(limits.maxY, rat.y));
                rat.vy *= -1;
            }
            rat.image.style.left = `${rat.x}px`;
            rat.image.style.top = `${rat.y}px`;
            const depth = 0.58 + (rat.y / Math.max(1, limits.maxY)) * 0.58;
            rat.image.style.setProperty("--rat-depth", depth.toFixed(2));
            rat.image.style.zIndex = String(Math.round(rat.y));
        }

        for (let firstIndex = 0; firstIndex < rats.length; firstIndex++) {
            const first = rats[firstIndex];
            if (first.fightUntil > now || first.fightCooldown > now) continue;
            for (let secondIndex = firstIndex + 1; secondIndex < rats.length; secondIndex++) {
                const second = rats[secondIndex];
                if (second.fightUntil > now || second.fightCooldown > now) continue;
                if (Math.hypot(first.x - second.x, first.y - second.y) < 44) {
                    startFight(first, second, now);
                    break;
                }
            }
        }

        window.requestAnimationFrame(animate);
    };

    window.addEventListener("resize", () => {
        const limits = bounds();
        for (const rat of rats) {
            rat.x = Math.min(rat.x, limits.maxX);
            rat.y = Math.min(rat.y, limits.maxY);
            rat.image.style.left = `${rat.x}px`;
            rat.image.style.top = `${rat.y}px`;
        }
    });
    window.requestAnimationFrame(animate);
})();
