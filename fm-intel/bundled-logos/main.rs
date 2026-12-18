// SPDX-License-Identifier: GPL-3.0-or-later

use fmlibre_core::{GamePictures, Picture};
use std::{
    env,
    io::{self, Write},
    path::PathBuf,
    process::ExitCode,
};

fn run() -> Result<(), Box<dyn std::error::Error>> {
    let mut args = env::args_os().skip(1);
    let catalog_dir = PathBuf::from(args.next().ok_or("missing FM27 Addressables folder")?);
    let id = args
        .next()
        .ok_or("missing FM ID")?
        .to_string_lossy()
        .parse::<u32>()?;
    let picture = match args.next().as_deref().and_then(|kind| kind.to_str()) {
        None | Some("club") => Picture::ClubLogo,
        Some("face") => Picture::Face,
        Some(_) => return Err("unknown graphic type".into()),
    };
    let pictures = GamePictures::open(&catalog_dir)?;
    if let Some(png) = pictures.make(picture, id)? {
        io::stdout().lock().write_all(&png)?;
    }
    Ok(())
}

fn main() -> ExitCode {
    match run() {
        Ok(()) => ExitCode::SUCCESS,
        Err(error) => {
            eprintln!("{error}");
            ExitCode::FAILURE
        }
    }
}
