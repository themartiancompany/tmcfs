#!/usr/bin/env node

// SPDX-License-Identifier: AGPL-3.0-or-later

/**    ----------------------------------------------------------------------
 *     Copyright ©
 *       Pellegrino Prevete
 *         2025
 * 
 *     All rights reserved
 *     ----------------------------------------------------------------------
 * 
 *     This program is free software: you can redistribute it and/or modify
 *     it under the terms of the GNU General Public License as published by
 *     the Free Software Foundation, either version 3 of the License, or
 *     (at your option) any later version.
 * 
 *     This program is distributed in the hope that it will be useful,
 *     but WITHOUT ANY WARRANTY; without even the implied warranty of
 *     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *     GNU General Public License for more details.
 * 
 *     You should have received a copy of the GNU General Public License
 *     along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

async function
  _opfs_module_get() {
    let
      _fs;
    try {
      const
        _fs_module =
          await import(
            "opfs");
      _fs =
        _fs_module.default;
    }
    catch(
      _error) {
      console.log(
        _error);
      const
        _msg =
          "Error importing the " +
          "'@themartiancompany/opfs' module " +
          "as 'opfs'. If you got this error " +
          "while bundling a webpack for a project " +
          "depending on this module double check its " +
          "'webpack.config.js' file or whether the " +
          "'opfs' module is listed in developer " +
          "dependencies and install them." +
          "I'm sorry for this inconvenience but " +
          "Node packagement system does not currently " +
          "distinguish 'development' from 'build' " +
          "dependencies.";
      console.error(
        _msg);
      throw _error;
    }
    return _fs;
}

async function
  _fs_module_auto_detect() {
    let
      _fs;
    if ( typeof window === 'undefined' &&
         ( typeof global !== 'undefined' && global.global === global ) &&
         typeof __webpack_require__ !== 'function' ) {
      const
        _fs_module =
          await import(
            "node:fs");
      _fs =
        _fs_module.default;
      _fs[
        "fsWorkerStart"] =
        _fs_worker_start_get(
          _fs);
    }
    else {
      _fs =
        await _opfs_module_get();
    }
    return _fs;
}

async function
  _fs_module_get(
    _module_name) {
    let
      _fs;
    const
      _module_name_type =
        typeof(
          _module_name);
    if ( _module_name == "" ||
         _module_name_type === 'undefined' ) {
      _fs =
        await _fs_module_auto_detect();
    }
    else if ( _module_name == 'opfs' ) {
      _fs =
        await _opfs_module_get();
    }
    else if ( _module_name == 'fs' ) {
      const
        _fs_module =
          await import(
            "node:fs");
      _fs =
        _fs_module.default;
      _fs[
        "fsWorkerStart"] =
        _fs_worker_start_get(
          _fs);
    }
    else {
      const
        _msg =
          "Unknown file system module " +
          `'${_module_name}'.`;
      const
        _error = {
          "msg":
            _msg
	};
      console.error(
        _msg);
      throw _error;
    }
    return _fs;
}

function
  _fs_worker_start_get(
    _fs_module) {
  let
    _fs_worker_start_fun;
  _fs_worker_start_fun =
    _fs_module.fsWorkerStart;
  const
    _fs_worker_start_fun_type =
      typeof(
        _fs_worker_start_fun);
  if ( _fs_worker_start_fun_type == "undefined" ) {
    _fs_worker_start_fun =
      function () {
        true;
      };
  }
  return _fs_worker_start_fun;
}

async function
  _is_dir_sync_get(
    _fs_module) {
  const
    _fs_module_type =
      typeof(
        _fs_module);
  if ( _fs_module_type === "undefined" ) {
    _fs_module =
      await _fs_module_auto_detect();
  }
  const
    _is_dir_sync =
      function(
        _path) {
        let
          _file_info,
          _is_dir;
        try {
          _file_info =
            _fs_module.statSync(
              _path);
          _is_dir =
            ! _file_info.isFile();
	}
        catch(
          _error) {
          const
            _code =
              _error[
                "code"];
          if ( _code == "ENOENT" ) {
            _is_dir =
              false;
	  }
	}
        return _is_dir;
      };
  return _is_dir_sync;
}

const
  _fs =
    await _fs_module_auto_detect();

_fs[
  "isDirSync"] =
  await _is_dir_sync_get(
    _fs);
_fs[
  "isDir"] =
  _fs[
    "isDirSync"];

export default _fs;

const
  getModule =
    _fs_module_get;

export {
  getModule
};

// Common Javascript exports

// module.exports =
//   _fs;
// module.exports.getModule =
//   _fs_module_get;
